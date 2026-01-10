using DoodleJump.Content.DinoJumpClasses.PD1;

namespace DoodleJump.Content.DinoJumpClasses.Platforms
{
    public class BouncyPlatform : PlatformBase
    {
        public BouncyPlatform()
        {
            Visualization = new SpriteSheet (GameSettings.PlatformTexture, GameSettings.PlatformRows, GameSettings.PlatformColumns,
                Position, GameSettings.PlatformSize, GameSettings.BouncyPlatformSpriteIndex, GameSettings.PlatformRotationSpeed);
        }
    }
}
