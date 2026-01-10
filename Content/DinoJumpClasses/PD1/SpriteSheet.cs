using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DoodleJump.Content.DinoJumpClasses.PD1
{
    public class SpriteSheet
    {

        //source rectagle get { calc}
        //uodate rotation += rotationspeed

        //constructor

        public Texture2D Texture2D { get; private set; }
        public int Row { get; private set; }
        public int Column { get; private set; }
        public Vector2 TopLeftPosition { get; set; }
        public Point Size { get; set; }
        public int SpriteIndex { get; set; }
        public Point SpriteSize
        {
            get
            {
                return new Point (Texture2D.Width/Column, Texture2D.Height/Row);
            }
        }

        public Rectangle DestinationRectangle
        {
            get
            {
                return new Rectangle(TopLeftPosition.ToPoint(), Size);
            }
        }

        public float Rotation { get; set; }
        public float RotationSpeed { get; set; }

        public SpriteSheet (Texture2D texture, int row, int column, Vector2 topLeftPosition, Point size, int spriteindex, float rotationSpeed)
        {
            Texture2D = texture;
            Row = row;
            Column = column;
            TopLeftPosition = topLeftPosition;
            Size = size;
            SpriteIndex = spriteindex;
            RotationSpeed = rotationSpeed;
        }

        public virtual void Update (GameTime gameTime)
        {
            Rotation += MathHelper.ToRadians(RotationSpeed);
        }
        private Rectangle SourceRectangle
        {
            get
            {
                int col = SpriteIndex % Column;
                int row = SpriteIndex / Column;
                int x = col * SpriteSize.X;
                int y = row * SpriteSize.Y;
                return new Rectangle(x, y,SpriteSize.X, SpriteSize.Y);
            }
        }
        public void Draw(SpriteBatch spriteBatch)
        {
            //spriteBatch.Draw(Texture2D, DestinationRectangle, SourceRectangle, Color.White);
            Draw(spriteBatch, SpriteEffects.None);
            
        }

        public virtual void Draw(SpriteBatch spriteBatch, SpriteEffects spriteEffects)
        {
            spriteBatch.Draw(Texture2D, DestinationRectangle, SourceRectangle,Color.White, 0f, Vector2.Zero,spriteEffects, 0f);
        }

    }
}

