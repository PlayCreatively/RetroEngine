using Microsoft.Xna.Framework;
using MonoGame.Entity;
using System.Collections.Generic;
using tainicom.Aether.Physics2D.Dynamics;

namespace MonoGame
{
	public static class Physics
	{
		static Vector2 gravity = Vector2.UnitY * 120f;

		public static readonly List<RigidBody> rigidBodies = new List<RigidBody>();

		//public static void Iterate()
		//{
		//	foreach (var rb in rigidBodies)
		//		rb.Iterate();

		//	for (int i = 0; i < rigidBodies.Count; i++)
		//		for (int o = i + 1; o < rigidBodies.Count; o++)
		//		{
		//			bool collision = rigidBodies[i].collider.Intersects(rigidBodies[o].collider);
		//			if (collision)
		//			{
		//				Vector2 dir = -rigidBodies[i].Position + rigidBodies[o].Position;
		//				dir.BinaryAbs();
		//				dir.Switch();

		//				rigidBodies[i].velocity.UnitMultiply(dir);
		//				rigidBodies[o].velocity.UnitMultiply(dir);

		//				//rigidBodies[i].gameObject.ToLastPos();
		//				//rigidBodies[o].gameObject.ToLastPos();
		//			}
		//		}

		//}

        public static World World;

		public static void Init()
		{
			World = new World(gravity);
		}
	}
}
