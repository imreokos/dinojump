using DoodleJump.Content.DinoJumpClasses.PD1;

namespace DoodleJump.Content.DinoJumpClasses.Platforms
{
    public class BreakblePlatform : PlatformBase
    {
        public BreakblePlatform()
        {
            Visualization = new SpriteSheet(GameSettings.PlatformTexture, GameSettings.PlatformRows, GameSettings.PlatformColumns,
                Position, GameSettings.PlatformSize, GameSettings.BreakablePlatformSpriteIndex, GameSettings.PlatformRotationSpeed);
        }
    }
}
