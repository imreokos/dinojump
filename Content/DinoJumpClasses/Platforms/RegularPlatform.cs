using DoodleJump.Content.DinoJumpClasses.PD1;

namespace DoodleJump.Content.DinoJumpClasses.Platforms
{
    internal class RegularPlatform : PlatformBase
    {
        public RegularPlatform()
        {
            Visualization = new SpriteSheet(GameSettings.PlatformTexture, GameSettings.PlatformRows, GameSettings.PlatformColumns,
               Position, GameSettings.PlatformSize, GameSettings.RegularPlatformSpriteIndex, GameSettings.PlatformRotationSpeed);
        }
    }


}
