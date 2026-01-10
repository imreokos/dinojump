using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;

namespace DoodleJump.Content.DinoJumpClasses.Other
{
    public class Bullets : GameObject
    {
        public Bullets(Vector2 startingPosition)
        {
            Visualization = new SpriteSheet(GameSettings.AvatarBulletsTexture, GameSettings.AvatarBulletsRows, GameSettings.AvatarBulletsColumns,
                startingPosition, GameSettings.BulletSize, GameSettings.BulletSpriteIndex, 0);
        }

        
    }
}
