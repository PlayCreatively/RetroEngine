using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using tainicom.Aether.Physics2D.Collision;

namespace MonoGame
{
	public static class Debug
	{
		internal static BasicEffect BasicEffect;
		internal static Stack<Action> drawCommands = new Stack<Action>();
		public static void Ray(Vector2 position, Vector2 direction)
		{
			drawCommands.Push(() => BasicEffect.DrawRay(position, direction));
		}
		public static void Line(Vector2 start, Vector2 end)
		{
			drawCommands.Push(() => BasicEffect.DrawLines(start, end));
		}
		public static void Line(RayCastInput ray)
		{
			drawCommands.Push(() => BasicEffect.DrawLines(ray));
		}
	}
}