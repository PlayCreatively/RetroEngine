using Microsoft.Xna.Framework;
using System;

namespace MonoGame.Entity
{
	public interface IComponent : IGameComponent, IUpdateable, IDisposable, IHasPosition
    {
        IGameObject GameObject { get; }
        internal void Initialize(IGameObject gameObject);
    }

	//public abstract class Component : Component<IGameObject>, IComponent<IGameObject>{ }

	public abstract class Component : GameComponent, IComponent
    {
		internal IGameObject gameObject;
		public IGameObject GameObject => gameObject;
		public Vector2 Position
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

		protected virtual void Start() { }

		protected override void Dispose(bool disposing)
		{
			Game.Components.Remove(this);
		}


		public Component() : base(GameLoop.Main) { }
	}
}
