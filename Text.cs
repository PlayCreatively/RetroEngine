using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics.CodeAnalysis;

namespace RetroEngine.Text;

public static class TextExtensions
{
	public static void Draw(this SpriteBatch spriteBatch, string text, in Vector2 position, Space space = Space.Screen)
		=> Draw(spriteBatch, text, position, TextSetting.Default, Color.White, space);
	public static void Draw(this SpriteBatch spriteBatch, string text, in Vector2 position, in TextSetting setting, Color color, Space space = Space.Screen)
		=> Draw(spriteBatch, new Text(text, setting), position, color, space);
	public static void Draw(this SpriteBatch spriteBatch, in Text text, in Vector2 position, Color color, Space space = Space.Screen)
	{
		spriteBatch.DrawString(text.Setting.Font, text.Value, position.DrawPosition(space), color, 0f, text.Alignment * (space == Space.Screen ? 1f : Units.Pixel2Unit), 1f, SpriteEffects.None, 0);
	}
}

public struct Text
{
	public TextSetting Setting { get; set; } = TextSetting.Default;

	[MemberNotNull(nameof(value))]
	public string Value
	{
		get => value;
		set
		{
			this.value = value;
			extents = Setting.Font.MeasureString(value);
		}
	}
	string value = string.Empty;

	public Vector2 Extents => extents;
	Vector2 extents;

	float XAlign => Setting.Align switch
	{
		Align.Left => 0f,
		Align.Middle => -extents.X * .5f,
		Align.Right => -extents.X,
		_ => throw new System.ArgumentOutOfRangeException(),
	};
	float YAlign => Setting.VerticalAlign switch
	{
		VerticalAlign.Bottom => 0f,
		VerticalAlign.Middle => -extents.Y * .5f,
		VerticalAlign.Top => -extents.Y,
		_ => throw new System.ArgumentOutOfRangeException(),
	};
	public Vector2 Alignment => new Vector2(XAlign, YAlign);

	public Text(string value) : this(value, default) { }
	public Text(string value, TextSetting setting)
	{
		Setting = setting;
		Value = value;
	}
}

public struct TextSetting
{
	public static readonly TextSetting Default = new();
	public const string DefaultFontName = "default";
	public static readonly SpriteFont DefaultFont = LoadFont(DefaultFontName);
	public SpriteFont Font { get; set; }
	public Align Align { get; set; }
	public VerticalAlign VerticalAlign { get; set; }
	public TextSetting(SpriteFont font, Align align = Align.Left, VerticalAlign verticalAlign = VerticalAlign.Bottom)
	{
		Font = font;
		Align = align;
		VerticalAlign = verticalAlign;
	}
	public static SpriteFont LoadFont(string font) => GameLoop.Main.Content.Load<SpriteFont>(@"fonts\" + font);

	public Vector2 CalculateExtents(string text) => Font.MeasureString(text);

	public Text MakeText(string value) => new Text(value, this);

	public TextSetting() : this(DefaultFont, Align.Left, VerticalAlign.Bottom) { }
	public TextSetting(Align align = Align.Left, VerticalAlign verticalAlign = VerticalAlign.Bottom) :
		this(DefaultFont, align, verticalAlign) { }
	public TextSetting(string font, Align align = Align.Left, VerticalAlign verticalAlign = VerticalAlign.Bottom) :
		this(LoadFont(font), align, verticalAlign) { }
}

public enum Align
{
	Left, Middle, Right
}
public enum VerticalAlign
{
	Bottom, Middle, Top
}