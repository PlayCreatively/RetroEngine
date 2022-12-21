using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using MonoGame.Extended.BitmapFonts;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace RetroEngine;

public static class Debug
{
    //internal static BasicEffect BasicEffect = new BasicEffect(GameLoop.Main.GraphicsDevice)
    //{
    //    VertexColorEnabled = true,
    //};
    internal static Stack<Action<SpriteBatch>> drawCommands = new();
    internal static Stack<Action<SpriteBatch>>[] spriteDrawCommands = new Stack<Action<SpriteBatch>>[2] { new(), new() };
    public static bool DisplayCollisionChecks { get; set; }
    public static bool DisplayIntersections { get; set; }
    public static bool DisplayColliders { get; set; }
    public static bool DisplayGrid { get; set; }
    public static Color Color;
    public enum DrawSpace { WorldSpace, CanvasSpace }

    [Conditional("DEBUG")]
    public static void Draw(string text, Vector2 position, float rotation = 0f, SpriteFont? font = null, Vector2 scale = default, Color color = default, float layerDepth = .5f, SpriteEffects spriteEffect = SpriteEffects.None, DrawSpace drawSpace = DrawSpace.WorldSpace)
    {
        if (string.IsNullOrEmpty(text))
            return;
        if (color == default)
            color = Color.White;
        if (scale == default)
            scale = Vector2.One;
        if (font == default)
            font = GameLoop.Main.Content.Load<SpriteFont>(@"fonts\default");

        spriteDrawCommands[(int)drawSpace].Push(spriteBatch => spriteBatch.DrawString(font, text, position.DrawPosition(Space.World), color, rotation, Vector2.Zero, scale, SpriteEffects.FlipVertically, layerDepth));
    }

    [Conditional("DEBUG")]
    public static void Draw(Texture2D texture, Vector2 position, float rotation = 0f, Vector2 scale = default, Color color = default, float layerDepth = .5f, SpriteEffects spriteEffect = SpriteEffects.None, DrawSpace drawSpace = DrawSpace.WorldSpace)
    {
        if (color == default)
            color = Color.White;
        if (scale == default)
            scale = Vector2.One;

        spriteDrawCommands[(int)drawSpace].Push(spriteBatch => spriteBatch.Draw(texture, position, null, color, rotation, texture.Bounds.Size.ToVector2(), scale, spriteEffect, layerDepth));
    }

    [Conditional("DEBUG")]
    public static void Ray(Vector2 position, Vector2 direction)
    {
        drawCommands.Push((sb) => sb.DrawLine(point: position.DrawPosition(Space.World), length: direction.Length() * Units.PixelsPerUnit, angle: (float)Math.Atan2(direction.Y, direction.X), Color.Red));
    }

    [Conditional("DEBUG")]
    public static void Line(Vector2 start, Vector2 end, float thickness = 1) => Line(start, end, Color.Red, thickness);

    [Conditional("DEBUG")]
    public static void Line(Vector2 start, Vector2 end, Color color, float thickness = 1)
    {
        drawCommands.Push((sb) => sb.DrawLine(start.DrawPosition(Space.World), end.DrawPosition(Space.World), color, thickness));
    }

    [Conditional("DEBUG")]
    public static void Custom(Action<SpriteBatch> drawCommand) => drawCommands.Push(drawCommand);

    public static class DrawColor
    {
        public static Color
            collider = Color.Orange,
            triggerCollider = Color.Green,
            staticCollider = Color.Red,
            disabledCollider = collider * .2f;

    }

    [Conditional("DEBUG")]
    /// <summary>
    /// Draws physics colliders
    /// </summary>
    internal static void DrawColliders(in SpriteBatch spriteBatch, IEnumerable<ICollidable> colliders)
    {
        Color color = Color.Pink;
        foreach (var collider in colliders)
        {
            
            if (collider.IsTrigger)
                color = DrawColor.triggerCollider;
            else if (collider.IsStatic)
                color = DrawColor.staticCollider;
            else
                color = DrawColor.collider;

            if (!collider.Enabled)
            {
                HslColor hslColor = color.ToHsl();
                hslColor = new HslColor(hslColor.H, hslColor.S * .3f, hslColor.L);
                color = hslColor.ToRgb();
            }

            if (collider.Shape is BoundingRectangle rectangle)
            {
                var rectangleInPixelSpace = new BoundingRectangle(collider.Position.DrawPosition(Space.World), rectangle.halfExtents * Units.Unit2Pixel);
                spriteBatch.DrawRectangle(rectangleInPixelSpace, color);
            }
            else if (collider.Shape is CircleF circle)
            {
                var circleInPixelSpace = new CircleF(collider.Position.DrawPosition(Space.World), circle.Radius * Units.PixelsPerUnit);
                spriteBatch.DrawCircle(circleInPixelSpace, (int)(circle.Radius * 10f), color);
            }

        }
    }

    [Conditional("DEBUG")]
    /// <summary>
    /// Draws grid in world space.
    /// </summary>
	internal static void DrawGrid(in SpriteBatch spriteBatch, int mapWidth, int mapHeight, Color color, int pixelsPerUnits)
    {
        int halfWidth = mapWidth / 2;
        int halfHeight = mapHeight / 2;


        for (int i = 0; i < mapHeight / pixelsPerUnits + 1; i++)
        {
            int yPos =
                (int)(Camera.position.Y) * pixelsPerUnits +
                -halfHeight +
                i * pixelsPerUnits;

            Color lineColor = color; // backgroundColor * (yPos % (Units.PixelsPerUnit * 2) == 0 ? 1.2f : 1.08f);

            spriteBatch.DrawLine(new Vector2(Camera.position.X * pixelsPerUnits - halfWidth, yPos), mapWidth, 0f, lineColor);
        }
        for (int i = 0; i < mapWidth / pixelsPerUnits + 1; i++)
        {
            int xPos =
                (int)(Camera.position.X) * pixelsPerUnits +
                -halfWidth +
                i * pixelsPerUnits;

            Color lineColor = color; // backgroundColor * (yPos % (Units.PixelsPerUnit * 2) == 0 ? 1.2f : 1.08f);

            spriteBatch.DrawLine(new Vector2(xPos, Camera.position.Y * pixelsPerUnits - halfHeight), mapHeight, 90f * (MathF.PI / 180f), lineColor);
        }
    }
}