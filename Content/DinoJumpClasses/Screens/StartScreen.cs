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
        private Vector2 _hardModeTextSize;
        private Vector2 _hardModeTextPosition;
        private Vector2 _onOffTextPosition;
        public override void Draw(SpriteBatch spriteBatch)
        {
            DrawTittle(spriteBatch);
            DrawStartInstructions(spriteBatch);
            DrawMoveInstructions(spriteBatch);
            DrawShootInstructions(spriteBatch);
            DrawUsefulTip(spriteBatch);
            DrawHardModeText(spriteBatch);
            DrawingOnOff(spriteBatch);

        }

        private void DrawTittle(SpriteBatch spriteBatch)
        {
            _titleSize = GameSettings.TitleFont.MeasureString(GameSettings.GameName);
            positionY = GameSettings.YDistanceAroundTitle;
            Vector2 position = new Vector2(GameSettings.WINDOWWIDTH / 2 - _titleSize.X / 2, positionY);
            spriteBatch.DrawString(GameSettings.TitleFont, GameSettings.GameName, position, Color.White);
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
        private void DrawHardModeText(SpriteBatch spriteBatch)
        {
            _hardModeTextSize = GameSettings.ArialFont.MeasureString(GameSettings.HardModeText);
            positionY += (int)(_thirdInstructionsSize.Y + GameSettings.YDistanceBetweenText);
            _hardModeTextPosition = new Vector2((int)(GameSettings.WINDOWWIDTH/2 -  _hardModeTextSize.X / 2 - 20), (int)positionY);
            spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.HardModeText, _hardModeTextPosition, Color.White);
        }
        private void DrawingOnOff(SpriteBatch spriteBatch)
        {
            _onOffTextPosition = new Vector2((int)_hardModeTextPosition.X + _hardModeTextSize.X , _hardModeTextPosition.Y);
            if (GameSettings.HardModeOn == false)
            {
                spriteBatch.DrawString(GameSettings.ArialFont,GameSettings.HardModeOffText, _onOffTextPosition, Color.White);
            }
            if (GameSettings.HardModeOn == true)
            {
                spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.HardModeOnText, _onOffTextPosition, Color.White);
            }
        }
        public override void Initialize()
        {
            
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
                        ToggleHardMode();
                    }
                }
            }

        }

        private void ToggleHardMode()
        {
            if (GameSettings.HardModeOn == false) { GameSettings.HardModeOn = true; }
            else if (GameSettings.HardModeOn == true) { GameSettings.HardModeOn = false;}
        }
    }
}
