using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace DoodleJump.Content.DinoJumpClasses.Screens
{
    public class StartScreen : ScreenBase
    {
        private int positionY;
        private Vector2 _titleSize;
        private Vector2 _firstInstructionSize;
        private Vector2 _secondInstructionSize;
        private Vector2 _thirdInstructionsSize;
        private Vector2 _aimAssistTextSize;
        private Vector2 _aimAssistTextPosition;
        private Vector2 _onOffTextPosition;
        private SpriteSheet _startScreenSprite;
        public override void Draw(SpriteBatch spriteBatch)
        {
            DrawTittle(spriteBatch);
            DrawStartScreenSprite(spriteBatch);
            DrawStartInstructions(spriteBatch);
            DrawMoveInstructions(spriteBatch);
            DrawShootInstructions(spriteBatch);
            DrawUsefulTip(spriteBatch);
            DrawAimAssistText(spriteBatch);
            DrawingOnOff(spriteBatch);
        }

        private void DrawTittle(SpriteBatch spriteBatch)
        {
            _titleSize = GameSettings.TitleFont.MeasureString(GameSettings.GameName);
            positionY = GameSettings.YDistanceAroundTitle;
            Vector2 position = new Vector2(GameSettings.WINDOWWIDTH / 2 - _titleSize.X / 2, positionY);
            spriteBatch.DrawString(GameSettings.TitleFont, GameSettings.GameName, position, Color.ForestGreen);
        }
        private void DrawStartScreenSprite(SpriteBatch spriteBatch)
        {
            if (_startScreenSprite != null)
            {
                _startScreenSprite.Draw(spriteBatch);
            }
        }
        private void DrawStartInstructions(SpriteBatch spriteBatch)
        {
            _firstInstructionSize = GameSettings.ArialFont.MeasureString(GameSettings.StartGameInstruction);
            positionY = (int)( positionY * 2 + _titleSize.Y);
            Vector2 position = new Vector2(GameSettings.WINDOWWIDTH / 2 - _firstInstructionSize.X / 2, positionY);
            spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.StartGameInstruction, position, Color.White);
        }
        private void DrawMoveInstructions(SpriteBatch spriteBatch)
        {
            _secondInstructionSize = GameSettings.ArialFont.MeasureString(GameSettings.ControlInstruction);
            positionY += (int)(_firstInstructionSize.Y + GameSettings.YDistanceBetweenText);
            Vector2 position = new Vector2((int)(GameSettings.WINDOWWIDTH / 2 - _secondInstructionSize.X / 2), (int)positionY);
            spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.ControlInstruction, position, Color.White);
        }
        private void DrawShootInstructions(SpriteBatch spriteBatch)
        {
            _thirdInstructionsSize = GameSettings.ArialFont.MeasureString(GameSettings.ShootInstruction);
            positionY += (int)(_secondInstructionSize.Y + GameSettings.YDistanceBetweenText);
            Vector2 position = new Vector2((int)(GameSettings.WINDOWWIDTH / 2 - _thirdInstructionsSize.X / 2), (int)positionY);
            spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.ShootInstruction, position, Color.White);
        }
        private void DrawUsefulTip(SpriteBatch spriteBatch)
        {
            Vector2 size = GameSettings.ArialFont.MeasureString(GameSettings.UseflTip);
            Vector2 position = new Vector2((int)(GameSettings.WINDOWWIDTH / 2 - size.X / 2), (int)GameSettings.WINDOWHEIGHT - 100);
            spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.UseflTip, position, Color.White);
        }
        private void DrawAimAssistText(SpriteBatch spriteBatch)
        {
            _aimAssistTextSize = GameSettings.ArialFont.MeasureString(GameSettings.AimAssistText);
            positionY += (int)(_thirdInstructionsSize.Y + GameSettings.YDistanceBetweenText);
            _aimAssistTextPosition = new Vector2((int)(GameSettings.WINDOWWIDTH/2 -  _aimAssistTextSize.X / 2 - 20), (int)positionY);
            spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.AimAssistText, _aimAssistTextPosition, Color.White);
        }
        private void DrawingOnOff(SpriteBatch spriteBatch)
        {
            _onOffTextPosition = new Vector2((int)_aimAssistTextPosition.X + _aimAssistTextSize.X , _aimAssistTextPosition.Y);
            if (GameSettings.AimAssistOn == true)
            {
                spriteBatch.DrawString(GameSettings.ArialFont,GameSettings.AimAssistOnText, _onOffTextPosition, Color.White);
            }
            if (GameSettings.AimAssistOn == false)
            {
                spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.AimAssistOffText, _onOffTextPosition, Color.White);
            }
        }
        public override void Initialize()
        {
            int spriteIndex = 0; 
            Point spriteSize = new Point(80, 80); 
            Vector2 spritePosition = new Vector2(
                GameSettings.WINDOWWIDTH / 2 - spriteSize.X / 2,  
                225  
            );
        
            _startScreenSprite = new SpriteSheet(
                GameSettings.PlayerBulletsTexture,  
                GameSettings.PlayerBulletsRows,      
                GameSettings.PlayerBulletsColumns,  
                spritePosition,
                spriteSize,
                spriteIndex, 
                0  
            );
        }

        public override void LoadContent(ContentManager content)
        {
            GameSettings.ArialFont = content.Load<SpriteFont>("Fonts/Arial");
            GameSettings.TitleFont = content.Load<SpriteFont>("Fonts/Title");
        }


        public override void Update(GameTime gameTime)
        {
            if (UserInput.IsKeyRelease(Keys.Space))
            {
                GameSettings.CurrentSong = GameSettings.PlaySong;
                MediaPlayer.Play(GameSettings.CurrentSong);
                GameSettings.ActiveScreen = GameSettings.PLayScreen;
                GameSettings.ActiveScreen.Initialize();
            }
            if (UserInput._previousMS.LeftButton == ButtonState.Pressed && UserInput._currentMS.LeftButton == ButtonState.Released)
            {
                if (UserInput._currentMS.Position.X >= _onOffTextPosition.X && UserInput._currentMS.Position.X <= _onOffTextPosition.X + 30)
                {
                    if (UserInput._currentMS.Position.Y >= _onOffTextPosition.Y && UserInput._currentMS.Position.Y <= _onOffTextPosition.Y + 30)
                    {
                        ToggleAimAssist();
                    }
                }
            }

        }

        private void ToggleAimAssist()
        {
            if (GameSettings.AimAssistOn == true) { GameSettings.AimAssistOn = false; }
            else if (GameSettings.AimAssistOn == false) { GameSettings.AimAssistOn = true;}
        }
    }
}
