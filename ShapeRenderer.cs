using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using System;

namespace RetroEngine;

public class ShapeRenderer<T> : Renderer where T: struct, IShapeF
{
    public T shape;
    public override Vector2 Extents => shape.HalfExtents;

    public ShapeRenderer() : this(default) { }
    public ShapeRenderer(T shape)
    {
        this.shape = shape;
    }

    public override void Draw(GameTime gameTime)
    {
        switch (shape)
        {
            case BoundingRectangle r:
                SpriteBatch.DrawRectangle(new BoundingRectangle((Position + r.Center) * Units.Unit2Pixel, r.halfExtents * Units.Unit2Pixel), Color);
                break;
            case CircleF c:
                SpriteBatch.DrawCircle(new CircleF((Position + c.Center) * Units.Unit2Pixel, c.Radius * Units.Unit2Pixel), (int)(8f * c.Diameter), Color);
                break;
            default:
                throw new NotImplementedException($"Drawing of type {typeof(T)} has not been implemented.");
        }
    }
}
