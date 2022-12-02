using Microsoft.Xna.Framework;


namespace RetroEngine;

public static class Time
{
	public static GameTime gameTime { get; internal set; }
	public static float deltaTime { get; internal set; }
	public static float Elapsed => (float)gameTime.TotalGameTime.TotalSeconds;
}