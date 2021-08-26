using Microsoft.Xna.Framework;
using System;

namespace MonoGame.Entity
{
	public abstract class Component : IUpdateable
	{
		internal GameObject gameObject { get; init; }
		public GameObject GameObject => gameObject;
		public T GetComponent<T>() where T : Component => gameObject.GetComponent<T>();
		public bool Enabled { get; set; }
		public int UpdateOrder { get; set; }

		public event EventHandler<EventArgs> EnabledChanged;
		public event EventHandler<EventArgs> UpdateOrderChanged;

		internal void InOnAssign(in GameObject gameObject) => OnAssign(gameObject);

		protected virtual void OnAssign(in GameObject gameObject) { }

		public Component() { }
		public Component(GameObject gameObject)
        {
			this.gameObject = gameObject;
			gameObject.components.Add(this);
        }

		public virtual void Init() { }
		public abstract void Update(GameTime gameTime);
	}
}
