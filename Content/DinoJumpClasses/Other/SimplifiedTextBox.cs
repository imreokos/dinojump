using System;
using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DoodleJump.Content.DinoJumpClasses.Other
{
    public class SimplifiedTextBox : TextControl
    {
        public SimplifiedTextBox(Point position, Point size, Color textColor, SpriteFont font)
            : base(position, size, "", textColor, font)
        {
        }
        public string PlaceholderText { get; set; } = "Enter name...";
        
        public bool HasKeyboardFocus { get; set; } = false;
        
        // Optional: Visual feedback
        private float _cursorBlinkTimer = 0f;
        private bool _showCursor = true;

        public override void UpdateLogic()
        {
            // Handle clicking to gain/lose focus
            if (IsLeftMouseClicked)
            {
                HasKeyboardFocus = IsPointInControlSurface(UserInput._currentMS.Position);
            }

            // Only process keyboard if focused
            if (!HasKeyboardFocus) return;

            // ESC to lose focus
            if (UserInput.IsKeyRelease(Keys.Escape))
            {
                HasKeyboardFocus = false;
                return;
            }

            // Process keyboard input
            foreach (Keys key in UserInput._currentKBS.GetPressedKeys())
            {
               if (!UserInput._previousKBS.IsKeyDown(key))
               {
                  if (key == Keys.Back && Text.Length > 0)
                  {
                     Text = Text.Substring(0, Text.Length - 1);
                  }
                  else if (Text.Length < GameSettings.MAXNAMECHARACTERS)
                  {
                     Text += KeyToString(key);
                  }
               }
            }
        }

        private string KeyToString(Keys key)
        {
            if (key == Keys.Space) return " ";
            
            // Check if Shift is held for uppercase
            bool shift = UserInput._currentKBS.IsKeyDown(Keys.LeftShift) || 
                        UserInput._currentKBS.IsKeyDown(Keys.RightShift);
            
            int i = (int)key;
            
            // Numbers
            if (i >= 48 && i <= 57)
                return ((char)i).ToString();
            
            // Letters
            else if (i >= 65 && i <= 90)
            {
                char c = (char)i;
                return shift ? c.ToString() : c.ToString().ToLower();
            }
            
            return "";
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            base.Draw(spriteBatch);
        
            // Draw placeholder if empty and not focused
            if (Text.Length == 0 && !HasKeyboardFocus)
            {
                Vector2 borders = Size.ToVector2() / 2 - Font.MeasureString(PlaceholderText) / 2;
                spriteBatch.DrawString(Font, PlaceholderText, Position.ToVector2() + borders, Color.Black);
            }

            base.Draw(spriteBatch);
            
            // Draw blinking cursor when focused
            if (HasKeyboardFocus)
            {
                _cursorBlinkTimer += 0.016f; //frame 
                if (_cursorBlinkTimer >= 0.5f)
                {
                    _showCursor = !_showCursor;
                    _cursorBlinkTimer = 0f;
                }
                
                if (_showCursor)
                {
                    Vector2 textSize = Text.Length > 0 ? Font.MeasureString(Text) : Vector2.Zero;
                    Vector2 borders = (Size.ToVector2() - textSize) / 2;
                    Vector2 cursorPos = Position.ToVector2() + borders + new Vector2(textSize.X, 0);
                    spriteBatch.DrawString(Font, "|", cursorPos, TextColor);
                }
            }
        }

        public override Color StrokeColor 
        { 
            get => HasKeyboardFocus ? Color.ForestGreen : Color.Gray; 
        }
    }
}