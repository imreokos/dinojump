using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;

namespace DoodleJump.Content.DinoJumpClasses.Platforms
{
    public class BreakblePlatform : PlatformBase
    {
        private bool _breaking = false;
        private float _breakTimer = 0f;
        private const float BREAK_DELAY = 0.2f;  // 0.2 seconds delay
    
        public BreakblePlatform()
        {
            Visualization = new SpriteSheet(GameSettings.PlatformTexture, GameSettings.PlatformRows, GameSettings.PlatformColumns,
                Position, GameSettings.PlatformSize, GameSettings.BreakablePlatformSpriteIndex, GameSettings.PlatformRotationSpeed);
        }
    
        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);
        
            if (_breaking)
            {
                _breakTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;
                if (_breakTimer >= BREAK_DELAY)
                {
                    IsActive = false;
                }
            }
        }
    
        public void Break()
        {
            _breaking = true;
        }
    }
}
