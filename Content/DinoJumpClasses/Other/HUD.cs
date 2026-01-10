using DoodleJump.Content.DinoJumpClasses.PD1;
using GeoSketch;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace DoodleJump.Content.DinoJumpClasses.Other
{
    internal class HUD : ScreenBase
    {
        public override void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.DrawRectangle(0, 0, GameSettings.WINDOWWIDTH, GameSettings.HUDTopBarHeight, Color.Black, Color.Black, 1);
            spriteBatch.DrawString(GameSettings.ArialFont, $"Your Score: {GameSettings.CurrentHighScore}", new Vector2(0, GameSettings.HUDTextOffsetFromTop), Color.White);
            Vector2 timeSize = GameSettings.ArialFont.MeasureString(GameSettings.time.ToString("0.00"));
            spriteBatch.DrawString(GameSettings.ArialFont, $"{GameSettings.time.ToString("0.00")}", new Vector2((int)(GameSettings.WINDOWWIDTH / 2 - timeSize.X/2), GameSettings.HUDTextOffsetFromTop), Color.White);
            
        }

        public override void Initialize() { }

        public override void LoadContent(ContentManager content) { }

        public override void Update(GameTime gameTime) { }

    }
}
