using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DoodleJump.Content.DinoJumpClasses.PD1
{
    public class SpriteSheetAnimations : SpriteSheet
    {
        public int MinSpriteIndex { get; private set; }
        public int MaxSpriteIndex { get; private set; }
        public int IdleSpriteIndex { get; private set; }
        public int AnimationDelayInFrames { get; private set; }
        public bool IsAnimationStopped { get; set; } = false;

        int _currentAnimationDelay = 0;

        public SpriteSheetAnimations(Texture2D texture, int row, int column, Vector2 topLeftPosition, Point size, 
            int spriteindex, int rotationSpeed,int minSpriteIndex, int maxSpriteIndex, int idleSpriteIndex,
            int animationDelayInFrames, int currentAnimationDelay)
                : base (texture,row,column,topLeftPosition,size,spriteindex,rotationSpeed)
        {
            MinSpriteIndex = minSpriteIndex;
            MaxSpriteIndex = maxSpriteIndex;
            IdleSpriteIndex = idleSpriteIndex;
            AnimationDelayInFrames = animationDelayInFrames;
            _currentAnimationDelay = currentAnimationDelay;
        }

        public void StartOrStopAnimation() => IsAnimationStopped = !IsAnimationStopped;
        public override void Update(GameTime gameTime)
        {
            if (IsAnimationStopped == true)
            {
                SpriteIndex = IdleSpriteIndex;
            }

            else if (_currentAnimationDelay >= AnimationDelayInFrames)
            {
                _currentAnimationDelay = 0; ;
                if (SpriteIndex <= MaxSpriteIndex && SpriteIndex >= MinSpriteIndex)
                {
                    SpriteIndex++;
                }
                if (SpriteIndex > MaxSpriteIndex)
                {
                    SpriteIndex = MinSpriteIndex;
                }
            }
            _currentAnimationDelay++;
        }
    }
}
