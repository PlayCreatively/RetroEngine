using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace MonoGame.Entity
{
	public class GameObject
	{
		public readonly string name;

		Vector2 _position;
		public Vector2 Position
		{
			get => _position;
			set => (LastPos, _position) = (_position, value);
		}
		public Vector2 LastPos { get; private set; }
		internal readonly List<Component> components = new List<Component>();

		public void ToLastPos()
		{
			Position = LastPos;
		}

		public bool GetComponent<T>(out T component) where T : Component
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

		public T GetComponent<T>() where T : Component
		{
			for (int i = 0, length = components.Count; i < length; i++)
				if (components[i] is T returnValue)
					return returnValue;
			return null;
		}

		public T AddComponent<T>() where T : Component, new()
		{
			T newComponent = new T()
			{
				gameObject = this
			};
			components.Add(newComponent);
			newComponent.InOnAssign(this);
            return newComponent;
		}

		public GameObject(string name)
		{
			this.name = name;
			GameLoop.Main.gameObjects.Add(this);
		}

		public GameObject(string name, params Component[] components) : this(name)
		{
			this.components = new List<Component>(components);
		}

		public void Init()
		{
			for (int i = 0; i < components.Count; i++)
				components[i].Init();
		}

		public void Update(GameTime gameTime)
		{
			for (int i = 0; i < components.Count; i++)
			{
				components[i].Update(gameTime);
			}
		}

	}
}
