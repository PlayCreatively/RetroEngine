using Microsoft.Xna.Framework;


namespace MonoGame
{
	public static class Time
	{
		public static GameTime gameTime { get; internal set; }
		public static float deltaTime { get; internal set; }
		public static float timeElapsed => (float)gameTime.TotalGameTime.TotalSeconds;
	}
}