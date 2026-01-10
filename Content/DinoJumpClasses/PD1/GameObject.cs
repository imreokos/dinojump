using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DoodleJump.Content.DinoJumpClasses.PD1
{
    public abstract class GameObject
    {
        public SpriteSheet Visualization { get; protected set; }
        public Vector2 TopLeftPosition
        {
            get
            {
                return Visualization.TopLeftPosition;
            }
            set
            {
                Visualization.TopLeftPosition = value;
            }
        }

        public Point Size
        {
            get { return Visualization.Size; }
            set { Visualization.Size = value; }
        }

        public bool IsActive { get; set; } = true;
        public Vector2 Velocity { get; set; } // This value is used in the Update method to change the TopLeftPosition

        public Vector2 Speed { get; set; }

        public float Rotation
        {
            get { return Visualization.Rotation; }
            set { Visualization.Rotation = value; }
        }
        public float InitialRotation
        {
            get
            {
                return MathF.PI / 2;
            }
        }

        public Rectangle DestinationRectangle
        {
            get { return new Rectangle(TopLeftPosition.ToPoint(), Size); }
        }

        public Rectangle HitBox
        {
            get { return DestinationRectangle; }
        }

        public Vector2 CenterPosition
        {
            get { return TopLeftPosition + Size.ToVector2() / 2f; }
        }
        public bool IsOutOfBounds
        {
            get
            {
                Rectangle destinationRectangle = Visualization.DestinationRectangle;
                if (destinationRectangle.Right < 0) return true;
                if (destinationRectangle.Left > GameSettings.WINDOWWIDTH) return true;
                if (destinationRectangle.Bottom < 0) return true; 
                if (destinationRectangle.Top > GameSettings.WINDOWHEIGHT) return true;
                else return false;
            }
        }


        public virtual void Update(GameTime gameTime)
        {
            if (IsActive == false) return;
            MoveGameObject(gameTime);
            if (IsOutOfBounds == true) IsActive = false;
            Visualization.Update(gameTime);
        }

        protected virtual void MoveGameObject(GameTime gameTime)
        {
            TopLeftPosition += Velocity;
        }

        public virtual void Draw (SpriteBatch spriteBatch)
        {
            if (IsActive == false) return;
            Visualization.Draw(spriteBatch);
        }

        public virtual bool IsCollidingWith(GameObject other)
        {
            if (!IsActive) return false;
            if (other.IsActive == false) return false;
            return Visualization.DestinationRectangle.Intersects(other.Visualization.DestinationRectangle);
        }
        

        
    }
}
