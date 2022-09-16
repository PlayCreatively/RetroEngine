using Microsoft.Xna.Framework;
using System.Collections.Generic;
#nullable enable

namespace MonoGame.Entity
{
	public interface IInitialize
	{
		void Initialize();
	}
	public interface IHasPosition
	{
		public Vector2 Position { get; set; }
	}

	public interface IGameObject : IHasPosition
	{
		string Name { get; }
		internal List<IComponent<IGameObject>> Components { get; }
		internal void Update();
    }

    public class GameObject : IGameObject
	{
		readonly string name;
		public string Name => name;

		public Vector2 Position { get; set; }
		public Vector2 Size { get; set; } = Vector2.One;
		internal readonly List<IComponent<IGameObject>> components = new ();
		List<IComponent<IGameObject>> IGameObject.Components => components;


		public bool GetComponent<T>(out T? component) where T : class, IGameComponent, IUpdateable 
		{
			component = null;
			for (int i = 0, length = components.Count; i < length; i++)
				if (components[i] is T returnValue)
                {
					component = returnValue;
					return true;
                }
			return false;
		}

		public T? GetComponent<T>() where T : Component<IGameObject>
		{
			for (int i = 0, length = components.Count; i < length; i++)
				if (components[i] is T returnValue)
					return returnValue;
			return null;
		}

		public T AddComponent<T>() where T : IComponent<IGameObject>, new()
		{
			T newComponent = new T();
			components.Add(newComponent);
			newComponent.Initialize(this);
            return newComponent;
		}

		void IGameObject.Update()
		{

		}

		public GameObject(string name)
		{
			this.name = name;
			GameLoop.Main.gameObjects.Add(this);
		}

		public GameObject(string name, params Component<IGameObject>[] components) : this(name)
		{
			this.components = new (components);
		}
	}
}
#nullable disable
