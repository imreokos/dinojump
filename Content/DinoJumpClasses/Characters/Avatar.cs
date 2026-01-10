using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace DoodleJump.Content.DinoJumpClasses.Characters
{
    public class Avatar : GameObject
    {
        public Avatar()
        {
            //Visualization = new SpriteSheet(GameSettings.AvatarTexture, GameSettings.AvatarRows, GameSettings.AvatarColumns,
            //    GameSettings.AvatarTopLeftPosition, GameSettings.AvatarSize, GameSettings.AvatarSpriteIndex, GameSettings.AvatarRotationSpeed);
            Visualization = new SpriteSheetAnimations(GameSettings.AvatarBulletsTexture, GameSettings.AvatarBulletsRows, GameSettings.AvatarBulletsColumns,
               GameSettings.AvatarTopLeftPosition, GameSettings.AvatarSize, GameSettings.AvatarSpriteIndex, (int)GameSettings.AvatarRotationSpeed,
               GameSettings.MinSpriteIndex, GameSettings.MaxSpriteIndex, GameSettings.IdleSpriteIndex, GameSettings.AnimationDelay,
               GameSettings.CurrentAnimationDelay);
        }

        public bool MovingUp { get; set; }
        public bool MovingLeft { get; set; }

        
        public override void Update(GameTime gameTime)
        {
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
                TopLeftPosition += GameSettings.AvatarSideSpeed;
                MovingLeft = false;
            }
            if (UserInput._currentKBS.IsKeyDown(Keys.A) || UserInput._currentKBS.IsKeyDown(Keys.Left))
            {
                TopLeftPosition -= GameSettings.AvatarSideSpeed;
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
