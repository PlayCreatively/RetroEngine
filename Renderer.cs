using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace MonoGame.Entity
{
	public interface IHasExtents : IHasPosition
	{
		Vector2 Extents { get; }
	}
	public sealed class Renderer : Component<IGameObject>, IHasExtents
	{
		public string textureName;
		public Texture2D texture2D;
		public bool flipX, flipY;
		public Color color = Color.White;
		public Vector2 offset = Vector2.Zero;
		public Vector2 Extents { get; private set; }
		public Vector2 Scale { get; set; } = Vector2.One;

		public void SetTexture(string fileName)
		{
			textureName = fileName;
			texture2D = GameLoop.Main.Content.Load<Texture2D>(fileName);
			Extents = new Vector2(texture2D.Width, texture2D.Height) * .5f * Units.Pixel2Unit;

			if(Enabled)
				GameLoop.Main.renderers.Add(this);
		}

		protected override void OnEnabledChanged(object sender, EventArgs args)
		{
			if (Enabled)
				GameLoop.Main.renderers.Add(this);
			else
				GameLoop.Main.renderers.Remove(this);
		}

		~Renderer()
        {
			GameLoop.Main.renderers.Remove(this);
        }


	}
}
