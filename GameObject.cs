using Microsoft.Xna.Framework;
using System.Collections.Generic;
#nullable enable

namespace MonoGame.Entity
{
	public interface IRequire<T> : IRequire where T : Component
	{
		T AssignRequired { set; }
	}
    public interface IRequire : IComponent
	{

	}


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
		IReadOnlyList<IComponent> Components { get; }
        internal List<IComponent> ComponentsIn { get; }
        internal void Update();

    }


    public class GameObject : IGameObject
	{
		readonly string name;
		public string Name => name;

		public Vector2 Position { get; set; }
		public Vector2 Size { get; set; } = Vector2.One;

		readonly List<IComponent> components = new ();
		public IReadOnlyList<IComponent> Components => components;
		List<IComponent> IGameObject.ComponentsIn => components;

		public bool GetComponent<T>(out T? component) where T : class, IGameComponent, IUpdateable 
		{
			for (int i = 0, length = components.Count; i < length; i++)
				if (components[i] is T returnValue)
                {
					component = returnValue;
					return true;
                }
			component = null;
			return false;
		}

		public T? GetComponent<T>() where T : class, IComponent
        {
			for (int i = 0, length = components.Count; i < length; i++)
				if (components[i] is T returnValue)
					return returnValue;
			return null;
		}

		void IGameObject.Update()
		{

		}

		public GameObject(string name)
		{
			this.name = name;
			GameLoop.Main.gameObjects.Add(this);
		}

		public GameObject(string name, params IComponent[] components) : this(name)
		{
			this.components = new (components);
		}
	}
}
#nullable disable
