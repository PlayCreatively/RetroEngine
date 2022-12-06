using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Diagnostics.CodeAnalysis;

namespace RetroEngine;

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

public interface IRenderable
{
	void Draw(SpriteBatch spriteBatch);
}

public abstract class Renderer : Component, IRenderable
{
	public Vector2 Offset { get; set; }
    public Color color = Color.White;

    /// <summary>
    /// World position of the <see cref="Renderer"/>.
    /// <code>GameObject.Position + Offset </code>
	/// Setting this position will move the <see cref="IGameObject"/> in relation to the Offset.
    /// </summary>
    public override Vector2 Position
    {
        get => gameObject.Position + Offset;
        set => gameObject.Position = value - Offset;
    }

    public abstract void Draw(SpriteBatch spriteBatch);

    protected override void Dispose(bool disposing)
    {
        GameLoop.Main.renderables.Remove(this);
        base.Dispose(disposing);
    }

    protected override void Initialize()
    {
        if (Enabled)
            GameLoop.Main.renderables.Add(this);
    }

    protected override void OnEnabledChanged(object sender, EventArgs args)
    {
        if (Enabled)
            GameLoop.Main.renderables.Add(this);
        else
            GameLoop.Main.renderables.Remove(this);
    }
}

public static partial class ComponentHelper
{
    public static T AddComponent<T>(this IGameObject gameObject, string textureName) where T : SpriteRenderer, IComponent
    {
        SpriteRenderer rend = new(textureName);

        ((IComponent)rend).Initialize(gameObject);
        return (T)rend;
    }
}

public class SpriteRenderer : Renderer, IHasExtents
{
	public string textureName;
	public Texture2D texture2D;
	public bool flipX, flipY;
	public Vector2 Extents { get; private set; }
	public Vector2 Scale { get; set; } = Vector2.One;

	public SpriteRenderer(string textureName)
	{
        SetTexture(textureName);
    }

    public override void Draw(SpriteBatch spriteBatch)
    {
        SpriteEffects spriteEffect = 0;
        if (flipX)
            spriteEffect |= SpriteEffects.FlipHorizontally;
        if (!flipY)
            spriteEffect |= SpriteEffects.FlipVertically;
        spriteBatch.Draw(texture2D, (Position-Offset).PixelUnits(), null, color, 0f, Extents.PixelUnits() + Offset, Scale, spriteEffect, .5f);

    }

    [MemberNotNull(nameof(textureName), nameof(texture2D))]
    public void SetTexture(string fileName)
	{
		textureName = fileName;
		texture2D = GameLoop.Main.Content.Load<Texture2D>("sprites\\"+fileName);
		Extents = new Vector2(texture2D.Width, texture2D.Height) * .5f * Units.Pixel2Unit;
	}

	

}
