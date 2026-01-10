using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DoodleJump.Content.DinoJumpClasses.Characters
{
    internal class MovingEnemy : EnemyBase
    {
        public MovingEnemy(int spriteIndex = GameSettings.MovingEnemySpriteIndex) : base(spriteIndex)
        {
        }

        public Vector2 XSpeed = new Vector2(GameSettings.MovingEnemySpeed, 0);
        public  bool HitRight {  get; set; }
        public  bool HitLeft { get; set; }
        public bool MovingLeft { get; set; } = false;

        public override void Update(GameTime gameTime)
        {
            Visualization.Update(gameTime);
            CheckingBounds();
            UpdateXMovement();
            TopLeftPosition += XSpeed;
            

        }

        private void CheckingBounds()
        {
            if (TopLeftPosition.X <= 0)
            {
                TopLeftPosition = new Vector2(0, TopLeftPosition.Y);
                HitLeft = true;
                HitRight = false;
            }
            else if (TopLeftPosition.X + GameSettings.EnemySize.X >= GameSettings.WINDOWWIDTH)
            {
                TopLeftPosition = new Vector2(GameSettings.WINDOWWIDTH - GameSettings.EnemySize.X, TopLeftPosition.Y);
                HitLeft = false;
                HitRight = true;
            }
        }

        private void UpdateXMovement()
        {

            if (HitRight)
            {
                XSpeed = new Vector2(-GameSettings.MovingEnemySpeed, 0);
                MovingLeft = true;
            }
            if (HitLeft)
            {
                XSpeed = new Vector2(GameSettings.MovingEnemySpeed, 0);
                MovingLeft = false;
            } 
        }
        public override void Draw(SpriteBatch spriteBatch)
        {
            SpriteEffects effects = MovingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Visualization.Draw(spriteBatch, effects);
        }
    }
}
