using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace RetroEngine;

public static class Extensions
{

    /// <summary>
    /// See if <typeparamref name="T"/> is in <paramref name="layer"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsInLayer<T>(this T hasLayerFlag, int layer) where T : IHasLayerFlag
    {
        return (1 << layer & hasLayerFlag.LayerFlag) != 0;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool Intersects<T>(this T collidable, T other) where T : ICollidable
    {
        return collidable.WorldShape.Intersects(other.WorldShape);
    }
    
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void EnableAll(this IList<IComponent> components)
    {
        EnableAll(components, true);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void EnableAll(this IList<IComponent> components, bool enable)
    {
        for (int i = 0; i < components.Count; i++)
            components[i].Enabled = enable;
    }


    #region Draw Overrides
    public static void DrawRay(this BasicEffect basicEffect, Vector2 start, Vector2 end)
            =>
        basicEffect.DrawLines(Color.Red, start, start + end);
    public static void DrawRay(this BasicEffect basicEffect, Color color, Vector2 start, Vector2 end)
        =>
    basicEffect.DrawLines(color, start, start + end);
    public static void DrawLines(this BasicEffect basicEffect, params Vector2[] vertices)
        =>
    basicEffect.DrawLines(Color.Red, vertices);
    #endregion

    public static void DrawLines(this BasicEffect basicEffect, Color color, params Vector2[] vertices)
    {
        basicEffect.CurrentTechnique.Passes[0].Apply();

        int length = vertices.Length;
        VertexPositionColor[] verticies = new VertexPositionColor[length];
        short[] indecies = new short[length];
        for (short i = 0; i < length; i++)
        {
            indecies[i] = i;
            verticies[i] = new VertexPositionColor(new Vector3(vertices[i], 0f), color);
        }
        basicEffect.GraphicsDevice.DrawUserIndexedPrimitives(PrimitiveType.LineStrip, verticies, 0, length, indecies, 0, length - 1);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 InvertY(this Vector2 vector)
    {
        vector.Y = -vector.Y;
        return vector;
    }

    public static Vector2 DrawPosition(this in Vector2 position, Space space)
    {
        return space switch
        {
            Space.World => (position.PixelUnits() - Camera.position.PixelUnits()),
            Space.Screen => position.GetRound(),
            _ => throw new ArgumentOutOfRangeException(nameof(space)),
        };
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 PixelPosition(this IHasPosition hasPosition) => hasPosition.Position.PixelUnits();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 PixelUnits(this in Vector2 v) => (v * Units.Unit2Pixel).GetRound();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 GetRound(this in Vector2 vector2)
        => new Vector2(MathF.Round(vector2.X), MathF.Round(vector2.Y));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 GetFloor(this in Vector2 vector2)
        => new Vector2(MathF.Floor(vector2.X), MathF.Floor(vector2.Y));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Point Divide(this Point point, int times) => new Point(point.X / times, point.Y / times);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Binary(ref this Vector2 vector)
    {
        vector = MathF.Abs(vector.X) > MathF.Abs(vector.Y)
            ? new Vector2(MathF.CopySign(1, vector.X), 0f)
            : new Vector2(0f, MathF.CopySign(1, vector.X));
    }
    public static Vector2 Normalized(in this Vector2 vector)
    {
        float num = 1f / (float)Math.Sqrt(vector.X * vector.X + vector.Y * vector.Y);
        return vector * num;
    }

    public static void BinaryAbs(ref this Vector2 vector)
    {
        vector = MathF.Abs(vector.X) > MathF.Abs(vector.Y)
            ? Vector2.UnitX
            : Vector2.UnitY;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Abs(ref this Vector2 vector)
        => new Vector2(MathF.Abs(vector.X), MathF.Abs(vector.Y));

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Switch(ref this Vector2 vector)
        => vector = new Vector2(vector.Y, vector.X);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void UnitMultiply(ref this Vector2 vector, Vector2 other)
        => vector = new Vector2(vector.X * other.X, vector.Y * other.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Top<T>(this T hasExtends) where T : IHasExtents, IHasPosition
        => hasExtends.Position - new Vector2(0f, hasExtends.Extents.Y);
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Vector2 Bottom<T>(this T hasExtends) where T : IHasExtents, IHasPosition
        => hasExtends.Position + new Vector2(0f, hasExtends.Extents.Y);


    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T AddComponent<T>(this IGameObject gameObject) where T : IComponent, new()
    {
        T newComponent = new();
        newComponent.Initialize(gameObject);
        return newComponent;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddComponent<T>(this IGameObject gameObject, T component) where T : IComponent
    {
        component.Initialize(gameObject);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryGetComponent<T>(this IGameObject gameObject, [NotNullWhen(true)] out T? component) where T : class
    {
        return (component = GetComponent<T>(gameObject)) != null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryGetComponent<T>(this IComponent component, [NotNullWhen(true)] out T? outComponent) where T : class
    {
        return (outComponent = GetComponent<T>(component.GameObject)) != null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T? GetComponent<T>(this IGameObject gameObject) where T : class
    {
        for (int i = 0, length = gameObject.Components.Count; i < length; i++)
            if (gameObject.Components[i] is T returnValue)
                return returnValue;
        return null;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T? GetComponent<T>(this IComponent component) where T : class
    {
        for (int i = 0, length = component.GameObject.Components.Count; i < length; i++)
            if (component.GameObject.Components[i] is T returnValue)
                return returnValue;
        return null;
    }

    public static void AddRequiredComponent<G, T>(this T requiree, out G required) where G : IComponent, new() where T : IComponent, IRequire<G>
    {
        required = requiree.GameObject.AddComponent<G>();
        requiree.AssignRequired = required;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DisposeAll<T>(this IList<T> disposables) where T : IDisposable
    {
        foreach (var disposable in disposables)
            disposable.Dispose();
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void DisposeAllContainingGameObjects<T>(this IList<T> disposables) where T : IComponent
    {
        foreach (var disposable in disposables)
            disposable.GameObject.Dispose();
    }

}