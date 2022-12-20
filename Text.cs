using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics.CodeAnalysis;

namespace RetroEngine
{

    public class Text : Renderer
    {
        public const string DefaultFont = "default";

        SpriteFont font;
        Vector2 extents;
        string value;
        public Align align { get; set; } = Align.Left;
        public VerticalAlign verticalAlign { get; set; } = VerticalAlign.Bottom;
        float xAlign => align switch
        {
            Align.Left => 0f,
            Align.Middle => -extents.X * .5f,
            Align.Right => -extents.X,
        };
        float yAlign => verticalAlign switch
        {
            VerticalAlign.Bottom => 0f,
            VerticalAlign.Middle => -extents.Y * .5f,
            VerticalAlign.Top => -extents.Y,
        };
        Vector2 alignment => new Vector2(xAlign, yAlign);

        public override Vector2 Extents => extents;
        public override Vector2 Offset
        {
            get => base.Offset - alignment;
            set => base.Offset = value; 
        }

        public string Value
        {
            get => value;
            set
            {
                this.value = value;
                extents = font.MeasureString(value);
            }
        }

        public enum Align
        {
            Left, Middle, Right
        }
        public enum VerticalAlign
        {
            Bottom, Middle, Top
        }

        public Text(): this(DefaultFont) { }

        public Text(string fontFileName)
        {
            Space = Space.Screen;
            value = string.Empty;
            SetFont(fontFileName);
        }

        [MemberNotNull(nameof(font))]
        public void SetFont(string fontFileName)
        {
            font = GameLoop.Main.Content.Load<SpriteFont>(@"fonts\" + fontFileName);
        }

        public void SetValue(string value) => this.value = value;

        // TODO: verify that the extents are correct

        public override void Draw(GameTime gameTime)
        {
            SpriteBatch.DrawString(font, value, DrawPositionWithoutOffset, Color, 0f, Offset, 1f, SpriteEffects.FlipVertically, 0f);
        }
    }
}