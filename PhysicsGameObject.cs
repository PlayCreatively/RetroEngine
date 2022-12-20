using Microsoft.Xna.Framework;
using MonoGame.Extended;
namespace RetroEngine;

public class PhysicsGameObject : GameObject
{
	bool supressCollision;

	public IReactableCollidable Collider { get; }
	public PhysicsComponent PhysicsComponent { get; }
	public Vector2 Velocity
	{
		get => PhysicsComponent.velocity;
		set => PhysicsComponent.velocity = value;
    }
	protected PhysicsGameObject(string name, IReactableCollidable collider) : base(name)
	{
		collider.Initialize(this);
		Collider = collider;
		PhysicsComponent = this.AddComponent<PhysicsComponent>();
		collider.OnCollisionEv += StopOnCollision;
	}

	protected void SupressCollision() => supressCollision = true;

	void StopOnCollision(CollisionEventArgs collisionArgs)
	{
		if (supressCollision || collisionArgs.Other.IsTrigger)
		{
			supressCollision = false;
			return;
		}

		Vector2 velocity = PhysicsComponent.velocity;
		Vector2 penVec = collisionArgs.PenetrationVector;

        //Clamp velocity from the impact direction
        if (penVec.Y != 0 &&
			penVec.Y < 0 && velocity.Y > 0 || penVec.Y > 0 && velocity.Y < 0)
            velocity.Y = 0;
		else if (penVec.X < 0 && velocity.X > 0 || penVec.X > 0 && velocity.X < 0)
			velocity.X = 0;

        PhysicsComponent.velocity = velocity;
    }

	public static PhysicsGameObject Create<T>(string name, T shape) where T : struct, IShapeF
	{
		return new PhysicsGameObject(name, new ReactiveCollider<T>() { Shape = shape });
	}
}