using Microsoft.Xna.Framework;
using MonoGame.Extended;
using System;
using System.Collections.Generic;

namespace RetroEngine;

public static class Camera
{
	static GameObject gameObject;
	public static GameObject GameObject => gameObject;
	public static Vector2 Position
	{
		get => gameObject.Position;
		set => gameObject.Position = value;
	}

	public static void Initialize()
	{
		gameObject = new GameObject("Camera");
		var collider = gameObject.AddComponent<ColliderComponent<BoundingRectangle>>();
		collider.Shape = new BoundingRectangle(Point2.Zero, Units.resolution.ToVector2() * .5f * Units.Pixel2Unit);
		collider.IsTrigger = true;
	}

	public enum ScreenPosition
	{
		WithinBounds, OnBounds, OutOfBounds
	}

	public static void PositionOnScreen(SpriteRenderer renderer, out ScreenPosition xPosition, out ScreenPosition yPosition)
	{
		Vector2 distanceFromCenter = -Position + renderer.Position;
		Vector2 distFromBounds = distanceFromCenter.Abs() - Units.unitsPerViewport;

		xPosition = GetPosition(distFromBounds.X, renderer.Extents.X);
		yPosition = GetPosition(distFromBounds.Y, renderer.Extents.Y);

		static ScreenPosition GetPosition(float distFromBounds, float textureScale)
		{
			//Case on boundary
			if (MathF.Abs(distFromBounds) <= textureScale)
				return ScreenPosition.OnBounds;
			//Case within boundary 
			else if (distFromBounds < textureScale)
				return ScreenPosition.WithinBounds;
			//Case outside boundary 
			else
				return ScreenPosition.OutOfBounds;
		}
	}
}