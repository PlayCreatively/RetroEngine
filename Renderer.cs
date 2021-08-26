using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGame.Entity
{
	public sealed class Renderer : Component
	{
		public string textureName;
		public Texture2D texture2D;

		public void SetTexture(string texture)
		{
			textureName = texture;
			texture2D = GameLoop.Main.Content.Load<Texture2D>(texture);
			GameLoop.Main.renderers.Add(this);
		}

		public RigidBody GenerateBody()
        {
			return new RigidBody(GameObject, texture2D.Bounds);
        }

		~Renderer()
        {
			GameLoop.Main.renderers.Remove(this);
        }

		public override void Update(GameTime gameTime)
		{

		}


	}
}
