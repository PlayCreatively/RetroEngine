using MonoGame.Extended;
namespace RetroEngine;

public class PhysicsGameObject : GameObject
{
	public ICollidableActor Collider { get; }
	public PhysicsComponent PhysicsComponent { get; }
	protected PhysicsGameObject(string name, ICollidableActor collider) : base(name)
	{
		collider.Initialize(this);
		Collider = collider;
		PhysicsComponent = this.AddComponent<PhysicsComponent>();
	}

	public static PhysicsGameObject Create<T>(string name, T shape) where T : struct, IShapeF
	{
		return new PhysicsGameObject(name, new ReactiveCollider<T>() { Shape = shape });
	}
}