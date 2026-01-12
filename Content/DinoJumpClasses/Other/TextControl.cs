using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DoodleJump.Content.DinoJumpClasses.Other
{
    public abstract class TextControl: ControlBase
    {
        public string Text { get; set; }
        public SpriteFont Font { get; set; }
        public virtual Color TextColor { get; set; }

        public TextControl(Point position, Point size, string text, Color textColor, SpriteFont font) 
            : base(position, size)
        {
            Text = text;
            TextColor = textColor;
            Font = font;
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
            if (Text.Length > 0)
            {
                Vector2 textSize = Font.MeasureString(Text);
                Vector2 borders = (Size.ToVector2() - textSize) / 2;
                spriteBatch.DrawString(Font, Text, Position.ToVector2() + borders, TextColor);
            }
        }
        
    }
}
