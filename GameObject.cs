using Microsoft.Xna.Framework;
using MonoGame.Extended;
using System;
using System.Collections.Generic;

namespace MonoGame.Entity
{
	public interface IRequire<T> : IRequire where T : IComponent
	{
		T AssignRequired { set; }
	}

    public interface IRequire<T, G> : IRequire where T : IComponent
    {
		void AssignRequired((T, G) required);
    }

    public interface IRequire : IComponent
	{

	}


    public interface IInitialize
	{
		void Initialize();
	}
	public interface IHasPosition: IMovable { }

    public interface IGameObject : IHasPosition, IDisposable
	{
		string Name { get; }
		IReadOnlyList<IComponent> Components { get; }
		/// <summary>
		/// Internal list of components
		/// </summary>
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

		void IGameObject.Update()
		{

		}

        public override string ToString() => name;

        public virtual void Dispose()
        {
			
			GC.SuppressFinalize(this);
        }

        public GameObject(string name)
		{
			this.name = name;
		}

		public GameObject(string name, params IComponent[] components) : this(name)
		{
			this.components = new (components);
		}
	}
}
