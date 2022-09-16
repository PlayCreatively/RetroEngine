using Microsoft.Xna.Framework;

namespace MonoGame.Entity
{
	public interface IComponent: IComponent<IGameObject>
	{
	}
	public interface IComponent<T> where T : IGameObject
	{
        T GameObject { get; }
        internal void Initialize(T gameObject);
    }

	//public abstract class Component : Component<IGameObject>, IComponent<IGameObject>{ }

	public abstract class Component<T> : GameComponent, IComponent<T> where T : IGameObject
    {
		internal T gameObject;
		public T GameObject => gameObject;
		public Vector2 Position
		{
			get => gameObject.Position;
			set => gameObject.Position = value;
		}

		public G AddComponent<G>(G component) where G : IComponent<IGameObject>, new()
		{
            G newComponent = new G();
            gameObject.Components.Add(newComponent);
            newComponent.Initialize(gameObject);
            return newComponent;
        }
		public G GetComponent<G>() where G : Component<IGameObject> => gameObject.GetComponent<G,T>();

		protected virtual void OnAssign(in GameObject gameObject) { }

		public void Initialize(T gameObject)
		{
			this.gameObject = gameObject;
			Game.Components.Add(this);
			Start();
		}

		~Component()
		{
			Game.Components.Remove(this);
		}
		protected virtual void Start() { }

		public Component() : base(GameLoop.Main) { }
	}
}
