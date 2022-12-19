using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace RetroEngine
{

    public class Text : Renderer
    {
        SpriteFont font;
        Vector2 extents;
        string value;

        public Text()
        {

        }

        public Text(string fontFileName, Vector2? position = null)
        {
            SetFont(fontFileName);
            if (position != null)
                this.Position = (Vector2)position;
        }

        public void SetFont(string fontFileName)
        {
            font = GameLoop.Main.Content.Load<SpriteFont>(fontFileName);
        }

        public void SetValue(string value) => this.value = value;

        // TODO: verify that the extents are correct
        public override Vector2 Extents => font.MeasureString(value);

        public override void Draw(GameTime gameTime)
        {
            SpriteBatch.DrawString(font, value, new Vector2(0, 0), Color, 0f, Vector2.Zero, 1f, SpriteEffects.FlipVertically, 0f);
        }
    }
}