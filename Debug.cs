using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.BitmapFonts;
using System;
using System.Collections.Generic;
using tainicom.Aether.Physics2D.Collision;

namespace MonoGame
{
	public static class Debug
	{
		//internal static BasicEffect BasicEffect = new BasicEffect(GameLoop.Main.GraphicsDevice)
  //      {
  //          VertexColorEnabled = true,
  //      };
		internal static Stack<Action<SpriteBatch>> drawCommands = new();
		internal static Stack<Action<SpriteBatch>>[] spriteDrawCommands = new Stack<Action<SpriteBatch>>[2] {new(), new()};

		public enum DrawSpace { WorldSpace, CanvasSpace }

        public static void Draw(string text, Vector2 position, float rotation = 0f, BitmapFont font = default, Vector2 scale = default, Color color = default, float layerDepth = .5f, SpriteEffects spriteEffect = SpriteEffects.None, DrawSpace drawSpace = DrawSpace.WorldSpace)
		{
            if (color == default)
                color = Color.White;
            if (scale == default)
                scale = Vector2.One;
			if(font == default)
                font = GameLoop.Main.Content.Load<BitmapFont>("font");

			spriteDrawCommands[(int)drawSpace].Push(spriteBatch => spriteBatch.DrawString(font, text, position, color, rotation, Vector2.Zero, scale, spriteEffect, layerDepth));
		}
        public static void Draw(Texture2D texture, Vector2 position, float rotation = 0f, Vector2 scale = default, Color color = default, float layerDepth = .5f, SpriteEffects spriteEffect = SpriteEffects.None, DrawSpace drawSpace = DrawSpace.WorldSpace)
        {
			if (color == default)
				color = Color.White;
			if (scale == default)
				scale = Vector2.One;

			spriteDrawCommands[(int)drawSpace].Push(spriteBatch => spriteBatch.Draw(texture, position, null, color, rotation, texture.Bounds.Size.ToVector2(), scale, spriteEffect, layerDepth));
        }
        public static void Ray(Vector2 position, Vector2 direction)
		{
			drawCommands.Push((sb) => sb.DrawLine(point: position * Units.PixelsPerUnit, length: direction.Length(), angle: (float)Math.Atan2(direction.Y, direction.X) * 180f / MathF.PI, Color.Red));
		}
		public static void Line(Vector2 start, Vector2 end)
		{
            drawCommands.Push((sb) => sb.DrawLine(start * Units.PixelsPerUnit, end * Units.PixelsPerUnit, Color.Red));
        }
    }
}