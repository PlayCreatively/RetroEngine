using Microsoft.Xna.Framework;
using System;

namespace RetroEngine;

public interface IComponent : IGameComponent, IUpdateable, IDisposable, IHasPosition
{
    IGameObject GameObject { get; }
    internal void Initialize(IGameObject gameObject);
	void LateUpdate(GameTime gameTime);
}
public abstract class Component : GameComponent, IComponent
{
	internal IGameObject gameObject;
	public virtual IGameObject GameObject => gameObject;

	public virtual Vector2 Position
	{
		get => gameObject.Position;
		set => gameObject.Position = value;
	}

	void IComponent.Initialize(IGameObject gameObject)
	{
		this.gameObject = gameObject;
		gameObject.ComponentsIn.Add(this);
		Game.Components.Add(this);
		Start();
	}

	protected virtual void LateUpdate(GameTime gameTime) { }
	void IComponent.LateUpdate(GameTime gameTime) => LateUpdate(gameTime);

	protected virtual void Start() { }

	protected override void Dispose(bool disposing)
	{
		Game.Components.Remove(this);
	}


	public Component() : base(GameLoop.Main) { }
}
