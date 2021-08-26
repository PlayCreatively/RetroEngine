using Microsoft.Xna.Framework;
using System.Threading;
using tainicom.Aether.Physics2D.Collision.Shapes;
using tainicom.Aether.Physics2D.Dynamics;

namespace MonoGame.Entity
{
	public class RigidBody : Component
	{
		public float gravity = 1f;
		//public Vector2 velocity;
		//public Rectangle collider = new Rectangle(0, 0, 1, 1);
		public Vector2 Position => Body.Position;

		public readonly Body Body;

		public RigidBody(GameObject gameObject) : base(gameObject)
        {
			Body = Physics.World.CreateBody(gameObject.Position, bodyType: BodyType.Dynamic);
			Body.CreateCircle(10, 10);
			Physics.rigidBodies.Add(this);
		}

		public RigidBody(GameObject gameObject, Rectangle bounds) : base(gameObject)
		{
			Body = Physics.World.CreateBody(gameObject.Position, bodyType: BodyType.Dynamic);
			Vector2 extends = new(bounds.Width * .5f, bounds.Height * .5f);
			Body.CreateRectangle(extends.X, extends.Y, 10, extends);
			Body.FixedRotation = true;
			Physics.rigidBodies.Add(this);
		}

		~RigidBody()
		{
			Physics.rigidBodies.Remove(this);
		}

		public void Iterate()
		{
			//velocity += Physics.gravity * gravity * Time.deltaTime;
			//gameObject.Position += velocity * Time.deltaTime;
			//collider.Location = gameObject.Position.ToPoint();
		}

		public override void Update(GameTime gameTime)
		{

		}
	}
}
