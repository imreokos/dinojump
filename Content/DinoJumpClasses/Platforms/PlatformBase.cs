using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;

namespace DoodleJump.Content.DinoJumpClasses.Platforms
{
    public abstract class PlatformBase : GameObject
    {
        public Vector2 Position
        {
            get
            {
                return new Vector2(GameSettings.random.Next(GameSettings.MinPlatformEnemyXPosition, GameSettings.MaxPlatformXPosition), 1);
            }
        }
        //public bool WasJumpedOn { get; set; } = false;
       

    }
}
