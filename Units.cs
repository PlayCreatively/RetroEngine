using Microsoft.Xna.Framework;

namespace MonoGame
{
	public static class Units
	{
		public static float Unit2Pixel { get; private set; }
		public static float Pixel2Unit { get; private set; }
		public static Point resolution { get; internal set; }
		public static Vector2 unitsPerViewport { get; private set; }
		public static Vector2 viewport2Unit { get; private set; }
		public static Vector2 viewport2Pixel { get; private set; }
		public static Vector2 Pixel2Viewport { get; private set; }
		static int pixelsPerUnit;
		public static int PixelsPerUnit
		{
			get => pixelsPerUnit;
			set
			{
				pixelsPerUnit = value;
				Unit2Pixel = value;
				Pixel2Unit = 1f / value;
				unitsPerViewport = new Vector2(resolution.X, resolution.Y) / pixelsPerUnit * .5f;
				viewport2Unit = new Vector2(1f / unitsPerViewport.X, 1f / unitsPerViewport.Y);
                viewport2Pixel = viewport2Unit * value;

            }
		}
	}
}