using Microsoft.Xna.Framework;
using MonoGame.Entity;
using System;
using System.Collections.Generic;
using static MonoGame.Camera;

namespace MonoGame
{
	public static class Camera
	{
		public static Vector2 position;

		public readonly static List<ScreenActor> OnScreen = new();

		public static void Update()
		{
			foreach (var actor in OnScreen)
			{
				//actor.onScreen(PositionOnScreen(actor.renderer));
			}
		}

		public enum ScreenPosition
		{
			WithinBounds, OnBounds, OutOfBounds
		}

		public static void PositionOnScreen(Renderer renderer, out ScreenPosition xPosition, out ScreenPosition yPosition)
		{
			Vector2 distanceFromCenter = -position + renderer.Position;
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

	public record ScreenActor(Renderer renderer, Action<ScreenPosition> onScreen);
}