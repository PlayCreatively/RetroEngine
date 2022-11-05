using Microsoft.Xna.Framework;
using tainicom.Aether.Physics2D.Dynamics;

namespace MonoGame
{
	public static class Physics
	{
		public static Vector2 Gravity
		{
			get => World.Gravity;
			set => World.Gravity = value;
		}


		public static World World { get; private set; } = new World(-Vector2.UnitY * 10f);

	}
}
