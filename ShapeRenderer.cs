using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGame.Extended;
using System;

namespace RetroEngine;

public class ShapeRenderer<T> : Renderer where T: IShapeF
{
    public T? shape;

    public override void Draw(SpriteBatch spriteBatch)
    {
        if(shape != null) 
            switch (shape)
            {
                case BoundingRectangle r:
                    spriteBatch.DrawRectangle(new BoundingRectangle((Position + r.Center) * Units.Unit2Pixel, r.halfExtents * Units.Unit2Pixel), color);
                    break;
                case CircleF c:
                    spriteBatch.DrawCircle(new CircleF((Position + c.Center) * Units.Unit2Pixel, c.Radius * Units.Unit2Pixel), (int)(8f * c.Diameter), color);
                    break;
                default:
                    throw new NotImplementedException($"Drawing of type {typeof(T)} has not been implemented.");
            }
    }
}
