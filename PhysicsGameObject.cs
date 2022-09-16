using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using tainicom.Aether.Physics2D.Dynamics;
using tainicom.Aether.Physics2D.Dynamics.Contacts;

#nullable enable
namespace MonoGame.Entity
{
	public class PhysicsGameObject : Body, IGameObject, IHasExtents
	{
		public readonly string name;
		public string Name => name;
		public float gravity = 1f;
		public Fixture? Fixture { get; private set; }

		public event Action<(Fixture, Contact)>? WhileCollision;
		public Vector2 Extents { get; private set; }

		public readonly List<(Fixture, Contact)> touching = new List<(Fixture, Contact)>();
		public bool IsTouching => touching.Count > 0;

		readonly List<IComponent<IGameObject>> components = new ();
        public List<IComponent<IGameObject>> Components => components;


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
				WhileCollision?.Invoke(touching[i]);
		}

		bool OnCollisionListener(Fixture sender, Fixture other, Contact contact)
		{
			if (!touching.Contains((other, contact)))
				touching.Add((other, contact));
			return true;
		}

		void OnSeparationListener(Fixture sender, Fixture other, Contact contact)
		{
			touching.Remove((other, contact));
		}

		public void CreateBody(Vector2 extends)
		{
			Extents = extends;
			Fixture = CreateRectangle(Extents.X * 2f, Extents.Y * 2f, 10, Vector2.Zero);
		}

		~PhysicsGameObject()
		{
			OnCollision -= OnCollisionListener;
			OnSeparation -= OnSeparationListener;
		}
	}
}

#nullable disable