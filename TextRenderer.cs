using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System.Diagnostics.CodeAnalysis;

namespace RetroEngine.Text
{
	public class TextRenderer: Renderer
	{
		public Text Text => text;
		Text text;
		public string Value
		{
			get => text.Value;
			set => text.Value = value;
		}
		public void SetTextSetting(TextSetting setting)
		{
			text.Setting = setting;
		}
		public override Vector2 Extents => Text.Extents;

		public override Vector2 Offset
		{
			get => base.Offset + Text.Alignment * (Space == Space.Screen ? 1f : Units.Pixel2Unit);
			set => base.Offset = value;
		}

		public TextRenderer() 
		{
			Space = Space.Screen;
		}

		public TextRenderer(string fontFileName): this()
		{
			SetFont(fontFileName);
		}

		public void SetFont(string fontFileName)
		{
			var newTextSetting = Text.Setting;
            newTextSetting.Font = TextSetting.LoadFont(fontFileName);
			text.Setting = newTextSetting;
        }

		public override void Draw(GameTime gameTime)
		{
			SpriteBatch.DrawString(Text.Setting.Font, Text.Value, DrawPositionWithoutOffset, Color, 0f, -DrawOffset , 1f, SpriteEffects.FlipVertically, 0f);
		}
	}
}