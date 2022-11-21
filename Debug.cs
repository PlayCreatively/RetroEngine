using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.BitmapFonts;
using MonoGame.Extended.Collisions;
using System;
using System.Collections.Generic;
using tainicom.Aether.Physics2D.Collision;

namespace MonoGame
{
	public static class Debug
	{
        //internal static BasicEffect BasicEffect = new BasicEffect(GameLoop.Main.GraphicsDevice)
        //{
        //    VertexColorEnabled = true,
        //};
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

        /// <summary>
        /// Draws physics colliders
        /// </summary>
        internal static void DrawColliders(in SpriteBatch spriteBatch, IEnumerable<QuadtreeData> entities)
        {
            foreach (var item in entities)
            {
                if (item.Target.Shape is RectangleF rectangle)
                {
                    var rectangleInPixelSpace = new RectangleF(
                        rectangle.X * Units.Unit2Pixel,
                        rectangle.Y * Units.Unit2Pixel,
                        rectangle.Width * Units.Unit2Pixel,
                        rectangle.Height * Units.Unit2Pixel
                    );
                    spriteBatch.DrawRectangle(rectangleInPixelSpace, Color.Orange);
                }
                else if (item.Target.Shape is CircleF circle)
                {
                    var circleInPixelSpace = new CircleF((Vector2)circle.Center * Units.PixelsPerUnit, circle.Radius * Units.PixelsPerUnit);
                    spriteBatch.DrawCircle(circleInPixelSpace, (int)(circle.Radius * 8f), Color.Orange);
                }
            }
        }

        /// <summary>
        /// Draws grid in world space.
        /// </summary>
		internal static void DrawGrid(in SpriteBatch spriteBatch, int mapWidth, int mapHeight, Color color)
		{
            int halfWidth = mapWidth / 2;
            int halfHeight = mapHeight / 2;


            for (int i = 0; i < mapHeight / Units.PixelsPerUnit + 1; i++)
            {
                int yPos =
                    (int)(Camera.position.Y) * Units.PixelsPerUnit +
                    -halfHeight +
                    i * Units.PixelsPerUnit;

                Color lineColor = color; // backgroundColor * (yPos % (Units.PixelsPerUnit * 2) == 0 ? 1.2f : 1.08f);

                spriteBatch.DrawLine(new Vector2(Camera.position.X * Units.PixelsPerUnit - halfWidth, yPos), mapWidth, 0f, lineColor);
            }
            for (int i = 0; i < mapWidth / Units.PixelsPerUnit + 1; i++)
            {
                int xPos =
                    (int)(Camera.position.X) * Units.PixelsPerUnit +
                    -halfWidth +
                    i * Units.PixelsPerUnit;

                Color lineColor = color; // backgroundColor * (yPos % (Units.PixelsPerUnit * 2) == 0 ? 1.2f : 1.08f);

                spriteBatch.DrawLine(new Vector2(xPos, Camera.position.Y * Units.PixelsPerUnit - halfHeight), mapHeight, 90f * (MathF.PI / 180f), lineColor);
            }
        }
    }
}