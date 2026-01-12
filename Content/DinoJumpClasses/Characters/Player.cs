using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DoodleJump.Content.DinoJumpClasses.Characters
{
    public class Player : GameObject
    {
        public Player()
        {
            Visualization = new SpriteSheetAnimations(GameSettings.PlayerBulletsTexture, GameSettings.PlayerBulletsRows, GameSettings.PlayerBulletsColumns,
               GameSettings.PlayerTopLeftPosition, GameSettings.PlayerSize, GameSettings.PlayerSpriteIndex, (int)GameSettings.PlayerRotationSpeed,
               GameSettings.MinSpriteIndex, GameSettings.MaxSpriteIndex, GameSettings.IdleSpriteIndex, GameSettings.AnimationDelay,
               GameSettings.CurrentAnimationDelay);
        }

        public bool MovingUp { get; set; }
        public bool MovingLeft { get; set; }

        
        public override void Update(GameTime gameTime)
        {
            if (Visualization is SpriteSheetAnimations anim)
            {
                anim.IsAnimationStopped=!MovingUp;
            }
            Visualization.Update(gameTime);
            ApplyGravity();
            UpdateXMovement();
        }

        private void ApplyGravity()
        {
            Velocity += GameSettings.gravity;
            TopLeftPosition += Velocity;
        }
        private void UpdateXMovement()
        {
            if (UserInput._currentKBS.IsKeyDown(Keys.D) || UserInput._currentKBS.IsKeyDown(Keys.Right))
            {
                TopLeftPosition += GameSettings.PlayerSideSpeed;
                MovingLeft = false;
            }
            if (UserInput._currentKBS.IsKeyDown(Keys.A) || UserInput._currentKBS.IsKeyDown(Keys.Left))
            {
                TopLeftPosition -= GameSettings.PlayerSideSpeed;
                MovingLeft = true;
            }
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            SpriteEffects effects = MovingLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
            Visualization.Draw(spriteBatch,effects);
        }
    }
}
