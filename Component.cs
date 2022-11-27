using Microsoft.Xna.Framework;
using System;

namespace MonoGame.Entity
{
    public interface IComponent<T>: IGameComponent, IUpdateable, IDisposable, IHasPosition
	{
        T GameObject { get; }
        internal void Initialize(T gameObject);
    }
    public interface IComponent: IComponent<IGameObject>
    {
    }

	public abstract class Component : Component<IGameObject>
	{

	}


    public abstract class Component<T> : GameComponent, IComponent<T> where T : IGameObject
    {
		internal T gameObject;
		public T GameObject => gameObject;
		IGameObject IComponent.GameObject => gameObject;

		public Vector2 Position
		{
			get => gameObject.Position;
			set => gameObject.Position = value;
		}

		void IComponent<T>.Initialize(T gameObject) { }
		void IComponent.Initialize(IGameObject gameObject)
		{
			this.gameObject = (T)gameObject;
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
