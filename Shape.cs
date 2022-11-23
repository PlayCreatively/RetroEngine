using MonoGame.Extended;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonoGame
{
    /// <summary>
    ///     Class that implements methods for shared <see cref="IShapeF" /> methods.
    /// </summary>
    public static class Shape
    {
        /// <summary>
        ///     Check if two shapes intersect.
        /// </summary>
        /// <param name="shapeA">The first shape.</param>
        /// <param name="shapeB">The second shape.</param>
        /// <returns>True if the two shapes intersect.</returns>
        public static bool Intersects(this IShapeF shapeA, in IShapeF shapeB)
        {
            var intersects = false;

            if (shapeA is BoundingRectangle rectangleA && shapeB is BoundingRectangle rectangleB)
            {
                intersects = rectangleA.Intersects(rectangleB);
            }
            else if (shapeA is CircleF circleA && shapeB is CircleF circleB)
            {
                intersects = circleA.Intersects(circleB);
            }
            else if (shapeA is BoundingRectangle rect1 && shapeB is CircleF circ1)
            {
                return Intersects(circ1, rect1);
            }
            else if (shapeA is CircleF circ2 && shapeB is BoundingRectangle rect2)
            {
                return Intersects(circ2, rect2);
            }

            return intersects;
        }

        /// <summary>
        ///     Checks if a circle and rectangle intersect.
        /// </summary>
        /// <param name="circle">Circle to check intersection with rectangle.</param>
        /// <param name="rectangle">Rectangle to check intersection with circle.</param>
        /// <returns>True if the circle and rectangle intersect.</returns>
        public static bool Intersects(in CircleF circle, in BoundingRectangle rectangle)
        {
            var closestPoint = rectangle.ClosestPointTo(circle.Center);
            return circle.Contains(closestPoint);
        }
    }
}
