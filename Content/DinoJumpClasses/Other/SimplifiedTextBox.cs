using System;
using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DoodleJump.Content.DinoJumpClasses.Other
{
    public class SimplifiedTextBox : TextControl
    {
        //private bool _hadKeyboardFocus = false;
        public SimplifiedTextBox(Point position, Point size, Color textColor, SpriteFont font)
            : base(position, size, "", textColor, font)
        {
        }

        public Boolean HasKeyboardFocus { get; set; } = false;  //complex to implement correct, naieve implementation here (see update)
        //public bool IsActive { get; private set; }

        public override void UpdateLogic()
        {
            if (IsLeftMouseClicked)
            {
                HasKeyboardFocus = IsPointInControlSurface(UserInput._currentMS.Position);
            }

            //if (HasKeyboardFocus) GameSettings.HadKeyboardFocus = true;
            if (!HasKeyboardFocus) return;

            foreach (Keys key in UserInput._currentKBS.GetPressedKeys())
            {
               if (!UserInput._previousKBS.IsKeyDown(key))
               {
                  if (key == Keys.Back && Text.Length > 0)
                     Text = Text.Substring(0, Text.Length - 1);
                  else if (Text.Length < GameSettings.MAXNAMECHARACTERS)
                     Text += KeyToString(key);
               }
            }
              
        }

        private string KeyToString(Keys key)
        {
            if (key == Keys.Space) return " ";
            int i = (int)key;
            if (i >= 48 && i <= 57)             //decimal value in enum keys
                return ((char)i).ToString();
            else if (i >= 65 && i <= 90)       //char value in enum keys
                return ((char)i).ToString();
            else
                return "";          //simple implementation: alfabet and digit only
        }

        public override Color StrokeColor { get => HasKeyboardFocus ? Color.ForestGreen : Color.Transparent; }

    }
}
