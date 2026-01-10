using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;

namespace DoodleJump.Content.DinoJumpClasses.Characters
{
    public abstract class EnemyBase : GameObject
    {
        public EnemyBase(int spriteIndex)
        {
            Visualization = new SpriteSheet(GameSettings.EnemiesTexture, GameSettings.EnemiesRows, GameSettings.EnemiesColumns, Position,
                GameSettings.EnemySize, spriteIndex, GameSettings.EnemyRotationSpeed);
        }
        public Vector2 Position
        {
            get
            {
                return new Vector2(GameSettings.random.Next(GameSettings.MinPlatformEnemyXPosition, GameSettings.MaxEnemyXPosition), 1 );
            }
        }

    }
}
