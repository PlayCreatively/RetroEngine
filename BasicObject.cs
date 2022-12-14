using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace RetroEngine;

/// <summary>
/// Visual physics game object
/// </summary>
public class BasicObject : PhysicsGameObject
{
	public SpriteRenderer Renderer { get; }
	public Vector2 Velocity
	{
		get => PhysicsComponent.velocity;
		set => PhysicsComponent.velocity = value;
	}

	protected BasicObject(string fileName, IReactableCollidable collider) : base(fileName, collider)
    {
		Renderer = this.AddComponent<SpriteRenderer>(fileName);
    }

    public static new BasicObject Create<T>(string name, T shape) where T : struct, IShapeF
    {
		return new BasicObject(name, new ReactiveCollider<T>() { Shape = shape });
	}

    public void SetTexture(string fileName)
	{
		Renderer.SetTexture(fileName);
	}
}
