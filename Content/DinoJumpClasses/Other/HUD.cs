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
            //Overlay
            Color hudColor = new Color(0, 0, 0, 100);
    
            spriteBatch.DrawRectangle(0, 0, GameSettings.WINDOWWIDTH, GameSettings.HUDTopBarHeight, 
                hudColor, hudColor, 1);
    
            // Score
            spriteBatch.DrawString(GameSettings.ArialFont, $"Score: {GameSettings.CurrentHighScore}", 
                new Vector2(2, GameSettings.HUDTextOffsetFromTop + 2), Color.Black);
            spriteBatch.DrawString(GameSettings.ArialFont, $"Score: {GameSettings.CurrentHighScore}", 
                new Vector2(0, GameSettings.HUDTextOffsetFromTop), Color.White);
    
            // Time
            Vector2 timeSize = GameSettings.ArialFont.MeasureString("Time: (0.00)");
            spriteBatch.DrawString(GameSettings.ArialFont, $"Time: {GameSettings.time.ToString("0.00")}", 
                new Vector2((int)(GameSettings.WINDOWWIDTH / 2 - timeSize.X/2) + 2, GameSettings.HUDTextOffsetFromTop + 2), Color.Black);
            spriteBatch.DrawString(GameSettings.ArialFont, $"Time: {GameSettings.time.ToString("0.00")}", 
                new Vector2((int)(GameSettings.WINDOWWIDTH / 2 - timeSize.X/2), GameSettings.HUDTextOffsetFromTop), Color.White);
        }
        public override void Initialize() { }

        public override void LoadContent(ContentManager content) { }

        public override void Update(GameTime gameTime) { }

    }
}
