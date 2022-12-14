using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using MonoGame.Extended;

namespace RetroEngine;

public class CollisionEventArgs : EventArgs
{
    /// <summary>
    /// Gets the object being collided with.
    /// </summary>
    public ICollidable Other { get; internal set; }

    /// <summary>
    /// Gets a vector representing the overlap between the two objects.
    /// </summary>
    /// <remarks>
    /// This vector starts at the edge of <see cref="Other"/> and ends at
    /// the Actor's location.
    /// </remarks>
    public Vector2 PenetrationVector { get; internal set; }
}

/// <summary>
/// A collider that gets notified about its collision, and can therefore react to it.
/// </summary>
public interface IReactableCollidable : ICollidable
{
    void SetTrigger(bool isTrigger);
    event Action<CollisionEventArgs>? OnCollisionEv;
    void OnCollision(CollisionEventArgs collisionInfo);
}

public interface IHasLayerFlag
{
    int LayerFlag { get; set; }
    bool HasLayer => LayerFlag != 0;
}
public interface IMaskable
{
    int Mask { get; }
    bool HasMask => Mask != int.MaxValue;
}

public interface ICollidable : IComponent, IHasLayerFlag, IMaskable
{
    bool IsTrigger { get; set; }
    Vector2 Offset { get; set; }
    IShapeF Shape { get; }
    /// <summary>
    /// Shape in world coordinates.
    /// </summary>
    IShapeF WorldShape
    {
        get
        {
            IShapeF newShape = Shape;
            newShape.Position = Position;
            return newShape;
        }
    }
    bool IsStatic { get; }

}

public static class Collider
{
    internal static readonly List<ICollidable> colliders = new(4);
    public static IReadOnlyList<ICollidable> Colliders => colliders;

    public static void AddToSimulation(ICollidable collidable)
    {
        colliders.Add(collidable);
    }

    public static void RemoveFromSimulation(ICollidable collidable)
    {
        colliders.Remove(collidable);
    }

    internal static void CheckCollisions()
    {
        var Colliders = Collider.colliders;
        for (int i = 0; i < Colliders.Count; i++)
            for (int o = i + 1; o < Colliders.Count; o++)
            {
                var collider1 = Colliders[i];
                var collider2 = Colliders[o];

                // Skip collision check if either is disabled
                if (!collider1.Enabled || !collider2.Enabled)
                    continue;
                // Skip collision check if one is trigger and other static
                if ((collider1.IsStatic && collider2.IsTrigger) || (collider1.IsTrigger && collider2.IsStatic))
                    continue;
                // Skip collision check if both are static
                if (collider1.IsStatic && collider2.IsStatic)
                    continue;

                // Skip collision check if either can not collide with the other
                if (!collider1.CanCollide(collider2.LayerFlag) || !collider2.CanCollide(collider1.LayerFlag))
                    continue;

                bool intersects = collider1.Intersects(collider2);
#if DEBUG
                if (Debug.DisplayCollisionChecks)
                {
                    var pos1 = collider1.Position * Units.PixelsPerUnit;
                    var pos2 = collider2.Position * Units.PixelsPerUnit;
                    Debug.Custom(sb => sb.DrawLine(pos1, pos2, intersects ? Color.Red : Color.Yellow));
                }
#endif
                if (intersects)
                    GenerateCollisionData(collider1, collider2);

            }
    }

    static void GenerateCollisionData(ICollidable colA, ICollidable colB)
    {
        // Generate list of collision Infos

        IShapeF shapeA = colA.Shape;
        IShapeF shapeB = colB.Shape;

        // TODO #01: find a better way to give shape with world position
        shapeA.Position = colA.Position;
        shapeB.Position = colB.Position;

        Vector2 penetrationVector = CalculatePenetrationVector(shapeA, shapeB);

        if (!colA.IsStatic && colA is IReactableCollidable actorA)
        {
            var collisionInfoA = new CollisionEventArgs()
            {
                Other = colB,
                PenetrationVector = -penetrationVector
            };
            actorA.OnCollision(collisionInfoA);
        }

        if (!colB.IsStatic && colB is IReactableCollidable actorB)
        {
            var collisionInfoB = new CollisionEventArgs()
            {
                Other = colA,
                PenetrationVector = penetrationVector
            };
            actorB.OnCollision(collisionInfoB);

        }
    }

    #region Penetration Vectors

    /// <summary>
    /// Calculate a's penetration into b
    /// </summary>
    /// <param name="a">The penetrating shape.</param>
    /// <param name="b">The shape being penetrated.</param>
    /// <returns>The distance vector from the edge of b to a's Position</returns>
    private static Vector2 CalculatePenetrationVector(IShapeF a, IShapeF b) => a switch
    {
        BoundingRectangle rectA when b is BoundingRectangle rectB
            => PenetrationVector(rectA, rectB),
        CircleF circA when b is CircleF circB
            => PenetrationVector(circA, circB),
        CircleF circA when b is BoundingRectangle rectB
            => PenetrationVector(circA, rectB),
        BoundingRectangle rectA when b is CircleF circB
            => PenetrationVector(rectA, circB),
        _
            => throw new NotSupportedException("Shapes must be either a CircleF or RectangleF"),
    };

    private static Vector2 PenetrationVector(RectangleF rect1, RectangleF rect2)
    {
        var intersectingRect = RectangleF.Intersection(rect1, rect2);

        //Draw intersecting rectangle
        if (Debug.DisplayIntersections)
        {
            var interRectInPixelSpace = new RectangleF((Vector2)intersectingRect.Position * Units.PixelsPerUnit, intersectingRect.Size * Units.PixelsPerUnit);
            Debug.Custom(sb => sb.DrawRectangle(interRectInPixelSpace, Color.HotPink));
        }

        Vector2 penetration;
        if (intersectingRect.Width < intersectingRect.Height)
        {
            var d = rect1.Center.X < rect2.Center.X
                ? intersectingRect.Width
                : -intersectingRect.Width;
            penetration = new Vector2(d, 0);
        }
        else
        {
            var d = rect1.Center.Y < rect2.Center.Y
                ? intersectingRect.Height
                : -intersectingRect.Height;
            penetration = new Vector2(0, d);
        }

        return penetration;
    }

    private static Vector2 PenetrationVector(CircleF circ1, CircleF circ2)
    {
        if (!circ1.Intersects(circ2))
        {
            return Vector2.Zero;
        }

        var displacement = Point2.Displacement(circ1.Center, circ2.Center);

        Vector2 desiredDisplacement;
        if (displacement != Vector2.Zero)
        {
            desiredDisplacement = displacement.NormalizedCopy() * (circ1.Radius + circ2.Radius);
        }
        else
        {
            desiredDisplacement = -Vector2.UnitY * (circ1.Radius + circ2.Radius);
        }


        var penetration = displacement - desiredDisplacement;
        return penetration;
    }

    private static Vector2 PenetrationVector(CircleF circ, RectangleF rect)
    {
        var collisionPoint = rect.ClosestPointTo(circ.Center);
        var cToCollPoint = collisionPoint - circ.Center;

        if (rect.Contains(circ.Center) || cToCollPoint.Equals(Vector2.Zero))
        {
            var displacement = Point2.Displacement(circ.Center, rect.Center);

            Vector2 desiredDisplacement;
            if (displacement != Vector2.Zero)
            {
                // Calculate penetration as only in X or Y direction.
                // Whichever is lower.
                var dispx = new Vector2(displacement.X, 0);
                var dispy = new Vector2(0, displacement.Y);
                dispx.Normalize();
                dispy.Normalize();

                dispx *= (circ.Radius + rect.Width / 2);
                dispy *= (circ.Radius + rect.Height / 2);

                if (dispx.LengthSquared() < dispy.LengthSquared())
                {
                    desiredDisplacement = dispx;
                    displacement.Y = 0;
                }
                else
                {
                    desiredDisplacement = dispy;
                    displacement.X = 0;
                }
            }
            else
            {
                desiredDisplacement = -Vector2.UnitY * (circ.Radius + rect.Height / 2);
            }

            var penetration = displacement - desiredDisplacement;
            return penetration;
        }
        else
        {
            var penetration = circ.Radius * cToCollPoint.NormalizedCopy() - cToCollPoint;
            return penetration;
        }
    }

    private static Vector2 PenetrationVector(RectangleF rect, CircleF circ)
    {
        return -PenetrationVector(circ, rect);
    }

    #endregion
}

/// <inheritdoc cref="IReactableCollidable"/>
/// <typeparam name="T">Type of shape for the collider.</typeparam>
public class ReactiveCollider<T> : ColliderComponent<T>, IReactableCollidable
    where T : struct, IShapeF
{
    bool isTrigger;
    public override bool IsTrigger => isTrigger;
    public void SetTrigger(bool isTrigger) => this.isTrigger = isTrigger;
    public override bool IsStatic => false;
    public event Action<CollisionEventArgs>? OnCollisionEv;

    public ReactiveCollider() : this(default) { }
    public ReactiveCollider(T shape)
    {
        Shape = shape;
    }

    void IReactableCollidable.OnCollision(CollisionEventArgs collisionInfo)
    {
        if (IsTrigger || collisionInfo.Other.IsTrigger)
        {
            OnCollisionEv?.Invoke(collisionInfo);
            return;
        }

        var penVec = collisionInfo.PenetrationVector;

        //if both objects are not static: displace each object by half the PenetrationVector.
        if (!IsStatic && !collisionInfo.Other.IsStatic)
            GameObject.Position += penVec * .5f;
        else
            GameObject.Position += penVec;

        PhysicsComponent? pc = GameObject.GetComponent<PhysicsComponent>();

        if (pc != null)
        {
            //Clamp velocity from the impact direction
            if (penVec.Y != 0 &&
                penVec.Y < 0 && pc.velocity.Y > 0 || penVec.Y > 0 && pc.velocity.Y < 0)
                pc.velocity.Y = 0;
            else if (penVec.X < 0 && pc.velocity.X > 0 || penVec.X > 0 && pc.velocity.X < 0)
                pc.velocity.X = 0;
        }

        OnCollisionEv?.Invoke(collisionInfo);
    }
}

/// <summary>
/// Simple generic collider that's static by default and does nothing on collision.
/// </summary>
/// <typeparam name="T"></typeparam>
public class ColliderComponent<T> : Component, ICollidable
    where T : struct, IShapeF
{
    public virtual bool IsTrigger { get; set; }

    public virtual bool IsStatic => true;

    public virtual int LayerFlag
    {
        get => GameObject.LayerFlag;
        set => GameObject.LayerFlag = value;
    }

    public bool HasLayer => LayerFlag != 0;
    public bool HasCustomMask => CustomMask != int.MaxValue;

    public virtual int CustomMask { get; set; } = int.MaxValue;
    public virtual int Mask
    {
        get => HasCustomMask ? CustomMask : HasLayer ? Physics.GetLayerFlagMask(LayerFlag) : int.MaxValue;
    }

    /// <summary>
    /// Offset of the collider from the GameObject.
    /// </summary>
    public Vector2 Offset
    {
        get => shape.Position;
        set => shape.Position = value;
    }
    private T shape;
    public T Shape
    {
        get => shape;
        set => shape = value;
    }
    IShapeF ICollidable.Shape => shape;

    /// <summary>
    /// World position of the <typeparamref name="T"/>.
    /// <code>GameObject.Position + Offset </code>
    /// </summary>
    public override Vector2 Position
    {
        get => GameObject.Position + Offset;
        set => GameObject.Position = value - Offset;
    }


    protected override void Initialize()
    {
        Collider.AddToSimulation(this);
    }

    protected override void OnEnabledChanged(object sender, EventArgs args)
    {
        if (Enabled)
            Collider.AddToSimulation(this);
        else
            Collider.RemoveFromSimulation(this);
    }
}
