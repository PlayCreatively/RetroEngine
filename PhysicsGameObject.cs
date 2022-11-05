using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using tainicom.Aether.Physics2D.Collision.Shapes;
using tainicom.Aether.Physics2D.Dynamics;
using tainicom.Aether.Physics2D.Dynamics.Contacts;

#nullable enable
namespace MonoGame.Entity
{
	public class PhysicsGameObject : Body, IGameObject, IHasExtents, IDisposable
	{
		public readonly string name;
		public string Name => name;
		public float gravity = 1f;

		public new string Tag { get => (string)base.Tag; set => base.Tag = value; }
		public Fixture? Fixture { get; private set; }

		public event Action<(Fixture, PhysicsGameObject, Contact)>? WhileCollisionEv;
		public event Action<(Fixture, PhysicsGameObject, Contact)>? OnCollisionEv;
		public event Action<(Fixture, PhysicsGameObject, Contact)>? OnSeparationEv;
		public Vector2 Extents { get; private set; }

		public readonly List<(Fixture, PhysicsGameObject, Contact)> touching = new();
		public bool IsTouching => touching.Count > 0;

		readonly List<IComponent> components = new ();
        public List<IComponent> Components => components;


		public PhysicsGameObject(string name) : this(name, Vector2.Zero) { }
		public PhysicsGameObject(string name, Vector2 position)
		{
			this.name = name;
			FixedRotation = true;
			BodyType = BodyType.Dynamic;
			Position = position;
			Physics.World.AddAsync(this);
			GameLoop.Main.gameObjects.Add(this);

			OnCollision += OnCollisionListener;
			OnSeparation += OnSeparationListener;
		}

		//TODO: Fix framerate
		void IGameObject.Update()
		{
            for (int i = 0, length = touching.Count; i < length; i++)
			{
				WhileCollisionEv?.Invoke(touching[i]);
			}

			
		}



		bool OnCollisionListener(Fixture sender, Fixture other, Contact contact)
		{
			var info = (other, (PhysicsGameObject)other.Body, contact);

            if (touching.Exists(d => d.Item2 == info.Item2))
				throw new Exception("added contact that already exists");

			touching.Add(info);

            OnCollisionEv?.Invoke(info);
			return true;
		}



		void OnSeparationListener(Fixture sender, Fixture other, Contact contact)
		{
            var info = (other, (PhysicsGameObject)other.Body, contact);
			if (!touching.Remove(info))
				throw new Exception("Can't remove item. Item not found");
            OnSeparationEv?.Invoke(info);
        }

        public void CreateBody(Vector2 extends)
		{
			Extents = extends;
			if (Fixture == null)
				Fixture = CreateRectangle(Extents.X * 2f, Extents.Y * 2f, 10, Vector2.Zero);
			else
				throw new Exception("Trying to create body when body alread exists");
        }

		/// <summary>
		/// Same as Dispose
		/// </summary>
		public void Destroy()
		{
			Dispose();
		}

		public void Dispose()
		{
            OnCollision -= OnCollisionListener;
            OnSeparation -= OnSeparationListener;
			components.DisposeAll();
			components.Clear();
			Fixture = null;

            World.RemoveAsync(this);
			GC.SuppressFinalize(this);
        }
    }
}

#nullable disable