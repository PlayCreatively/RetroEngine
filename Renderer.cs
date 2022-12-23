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

public enum Space
{
    World,
    Screen,
}

public interface IRenderer : IDrawable
{
    Color Color { get; set; }
    Vector2 Offset { get; set; }
    Vector2 Extents { get; }
}

public abstract class Renderer : Component, IRenderer
{
    public virtual Vector2 Offset { get; set; }
    public virtual Color Color { get; set; } = Color.White;
    public abstract Vector2 Extents { get; }
    public Space Space { get; set; }

    /// <summary>
    /// Position coordinates for the <see cref="Renderer"/> according to its <see cref="Space"/>.
    /// </summary>
    protected Vector2 DrawPosition => Position.DrawPosition(Space);

    /// <summary>
    /// <inheritdoc cref="DrawPosition"/> Without using <see cref="Offset"/>.
    /// </summary>
    protected Vector2 DrawPositionWithoutOffset => (Position - Offset).DrawPosition(Space);

    public GraphicsDevice GraphicsDevice => Game.GraphicsDevice;
    public SpriteBatch SpriteBatch => Game.SpriteBatch;

    /// <summary>
    /// World position of the <see cref="Renderer"/>.
    /// <code>GameObject.Position + Offset </code>
	/// Setting this position will move the <see cref="IGameObject"/> in relation to the Offset.
    /// </summary>
    public override Vector2 Position
    {
        get => base.Position + Offset;
        set => base.Position = value;
    }

    private bool _initialized;

    private bool _disposed;

    private int _drawOrder;

    private bool _visible = true;

    public int DrawOrder
    {
        get => _drawOrder;
        set
        {
            if (_drawOrder != value)
            {
                _drawOrder = value;
                OnDrawOrderChanged(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// If is visible or not. 
    /// <br/>
    /// NB! Not visible if <see cref="Component.Enabled"/> is false
    /// </summary>
    public bool Visible
    {
        get => _visible && Enabled;
        set
        {
            if (_visible != value)
            {
                _visible = value;
                OnVisibleChanged(this, EventArgs.Empty);
            }
        }
    }

    public event EventHandler<EventArgs>? DrawOrderChanged;

    public event EventHandler<EventArgs>? VisibleChanged;

    protected override void Initialize()
    {
        if (!_initialized)
        {
            _initialized = true;
            LoadContent();

            GameLoop.Main.renderables.Add(this);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            _disposed = true;
            UnloadContent();

            GameLoop.Main.renderables.Remove(this);
        }
    }

    protected virtual void LoadContent() { }

    protected virtual void UnloadContent() { }

    public abstract void Draw(GameTime gameTime);

    protected virtual void OnVisibleChanged(object sender, EventArgs args)
    {
        VisibleChanged?.Invoke(sender, args);
    }

    protected virtual void OnDrawOrderChanged(object sender, EventArgs args)
    {
        DrawOrderChanged?.Invoke(sender, args);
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
    Vector2 extents;
    public override Vector2 Extents => extents;
    public Vector2 Scale { get; set; } = Vector2.One;

    public SpriteRenderer(string textureName)
    {
        SetTexture(textureName);
    }

    public override void Draw(GameTime gameTime)
    {
        SpriteEffects spriteEffect = 0;
        if (flipX)
            spriteEffect |= SpriteEffects.FlipHorizontally;
        if (!flipY)
            spriteEffect |= SpriteEffects.FlipVertically;
        SpriteBatch.Draw(texture2D, DrawPositionWithoutOffset, null, Color, 0f, (Extents + Offset).PixelUnits(), Scale, spriteEffect, .5f);

    }

    [MemberNotNull(nameof(textureName), nameof(texture2D))]
    public void SetTexture(string fileName)
    {
        textureName = fileName;
        texture2D = GameLoop.Main.Content.Load<Texture2D>("sprites\\" + fileName);
        extents = new Vector2(texture2D.Width, texture2D.Height) * .5f * Units.Pixel2Unit;
    }



}
