using System;
using DoodleJump.Content.DinoJumpClasses.PD1;
using GeoSketch;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DoodleJump.Content.DinoJumpClasses.Other
{
    public abstract class ControlBase
    {
        public Point Position { get; private set; }
        public Point Size { get; private set; }
        public virtual Color FillColor { get; set; } = Color.LightBlue;
        public virtual Color StrokeColor { get; set; } = Color.Black;

        protected ControlBase(Point position, Point size)
        {
            Position = position;
            Size = size;
        }

        public void Update()
        {
            UpdateLogic();
        }

        public virtual void UpdateLogic()
        {

        }

        public virtual void Draw(SpriteBatch spriteBatch)
        {
            Rectangle dr = DestinationRectangle;
            spriteBatch.DrawRectangle(dr.X, dr.Y, dr.Width, dr.Height, FillColor, StrokeColor, 2);
        }

        public virtual Rectangle DestinationRectangle
        {
            get
            {
                return new Rectangle(Position, Size);
            }
        }

        public virtual bool IsPointInControlSurface(Point point)
        {
            return DestinationRectangle.Contains(point);
        }

        public Boolean IsLeftMouseClicked
        {
            get
            {
                return UserInput._currentMS.LeftButton == ButtonState.Pressed && UserInput._previousMS.LeftButton == ButtonState.Released;
            }
        }

        public bool IsControlLeftMouseClicked
        {
            get
            {
                return IsLeftMouseClicked
                  && IsPointInControlSurface(UserInput._currentMS.Position)
                  ;
            }
        }
        public bool IsKeyReleased   //no double key combinations (shift, ..)
        {
            get
            {
                return UserInput._currentKBS.GetPressedKeyCount() == 0
                    && UserInput._previousKBS.GetPressedKeyCount() == 1;
            }
        }

        public bool IsKeyPressed
        {
            get
            {
                return UserInput._currentKBS.GetPressedKeyCount() == 1 && UserInput._previousKBS.GetPressedKeyCount() == 0;
            }
        }
        public Keys ReleasedKey   //empty string if unknown char
        {
            get
            {
                var keys = UserInput._previousKBS.GetPressedKeys();
                if (keys.Length != 0 )
                    return UserInput._previousKBS.GetPressedKeys()[0];
                return Keys.None;
                
            }
        }
    }
}
