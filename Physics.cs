using Microsoft.Xna.Framework;
using System;

namespace MonoGame
{
	public static class Physics
	{
		static Vector2 gravity;
		public static Vector2 Gravity
		{
			get => gravity; 
			set
			{
                gravity = value;
                GravityYSqrt = MathF.Sqrt(MathF.Abs(value.Y)) * MathF.Sign(value.Y);
            }
		}
		public static float GravityYSqrt { get; set; }

	}
}
