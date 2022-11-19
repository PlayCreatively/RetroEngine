using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics.CodeAnalysis;

namespace MonoGame.Entity
{
	public interface IHasExtents : IHasPosition
	{
		Vector2 Extents { get; }
	}

	public enum ZIndex
    {
		background = -100,
		@default = 0,
		foreground = 100,
	}

	public static partial class ComponentHelper
	{
		public static T AddComponent<T>(this IGameObject gameObject, string textureName) where T: Renderer, IComponent
		{
			Renderer rend = new (textureName);

			((IComponent)rend).Initialize(gameObject);
			return (T)rend;
		}
	}

	public class Renderer : Component, IHasExtents
	{
		
		public string textureName;
		public Texture2D texture2D;
		public bool flipX, flipY;
		public Color color = Color.White;
		/// <summary>
		/// Is not implemented properly!
		/// </summary>
		public Vector2 offset = Vector2.Zero;
		public Vector2 Extents { get; private set; }
		public Vector2 Scale { get; set; } = Vector2.One;

		public Renderer(string textureName)
		{
			SetTexture(textureName);

            if (Enabled)
                GameLoop.Main.renderers.Add(this);
        }

        [MemberNotNull(nameof(textureName), nameof(texture2D))]
        public void SetTexture(string fileName)
		{

			textureName = fileName;
			texture2D = GameLoop.Main.Content.Load<Texture2D>("sprites\\"+fileName);
			Extents = new Vector2(texture2D.Width, texture2D.Height) * .5f * Units.Pixel2Unit;
		}

		protected override void Dispose(bool disposing)
		{
			GameLoop.Main.renderers.Remove(this);
			base.Dispose(disposing);

        }

        protected override void OnEnabledChanged(object sender, EventArgs args)
		{
			if (Enabled)
				GameLoop.Main.renderers.Add(this);
			else
				GameLoop.Main.renderers.Remove(this);
		}

	}
}
