using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Entity;
using System;

namespace MonoGame
{
	public static class Program
	{
		public static GameLoop CurrentGame => game;
		static GameLoop game;
		[STAThread]
		static void Main()
		{
			using (game = new GameLoop())
				game.Run();
		}

		public static void Binary(ref this Vector2 vector)
		{
			vector = MathF.Abs(vector.X) > MathF.Abs(vector.Y)
				? new Vector2(MathF.CopySign(1, vector.X), 0f)
				: new Vector2(0f, MathF.CopySign(1, vector.X));
		}

		public static void BinaryAbs(ref this Vector2 vector)
		{
			vector = MathF.Abs(vector.X) > MathF.Abs(vector.Y)
				? Vector2.UnitX
				: Vector2.UnitY;
		}

		public static void Switch(ref this Vector2 vector)
			=> vector = new Vector2(vector.Y, vector.X);

		public static void UnitMultiply(ref this Vector2 vector, Vector2 other)
			=> vector = new Vector2(vector.X * other.X, vector.Y * other.Y);

		public static void Draw(this GraphicsDevice graphicsDevice, Color color, params Vector2[] vertices)
		{
			int length = vertices.Length;
			VertexPositionColor[] verticies = new VertexPositionColor[length];
			short[] indecies = new short[length];
			for (short i = 0; i < length; i++)
			{
				indecies[i] = i;
				verticies[i] = new VertexPositionColor(new Vector3(vertices[i], 0), color);
			}

			graphicsDevice.DrawUserIndexedPrimitives(PrimitiveType.LineStrip, verticies, 0, length, indecies, 0, length - 1);
		}
	}
}

namespace MonoGame
{

	public static class Time
	{
		public static GameTime gameTime;
		public static float deltaTime { get; internal set; }
	}

	public static class Extensions
	{
		public static Vector2 GetRound(this Vector2 vector2)
			=> new Vector2(MathF.Round(vector2.X), MathF.Round(vector2.Y));

		public static Point Divide(this Point point, int times) => new Point(point.X / times, point.Y / times);

	}
}