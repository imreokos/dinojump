using DoodleJump.Content.DinoJumpClasses.Other;
using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace DoodleJump.Content.DinoJumpClasses.Screens
{
    public class GameOverScreen : ScreenBase
    {
        private int positionY { get; set; } = 0;
        private Vector2 _titleSize;
        private Vector2 _youDiedTextSize;
        private Vector2 _restartTextSize;
        private Vector2 _currentPlayerHighScoreTextSize;
        private HighscoreTable _highscoreTable = new HighscoreTable();
        SimplifiedTextBox _nameTextBox = new SimplifiedTextBox(new Point(0,0), new Point(0,0), Color.Blue, GameSettings.ArialFont);
        private bool  _enteringName = false;
        private bool _scoreSubmitted { get; set; } = false;
        private SpriteSheet _gameOverSprite;
        
        public override void Draw(SpriteBatch spriteBatch)
        {
            DrawGameOverSprite(spriteBatch);
            DrawTitle(spriteBatch);
            DrawGameOver(spriteBatch);
            DrawRestartInstructions(spriteBatch);
            DrawCurrentPlayerHighScore(spriteBatch);
            DrawTextBoxAndTable(spriteBatch);
        }

        #region drawing
        private void DrawGameOverSprite(SpriteBatch spriteBatch)
        {
            if (_gameOverSprite != null)
            {
                _gameOverSprite.Draw(spriteBatch);
            }
        }
        private void DrawTitle(SpriteBatch spriteBatch)
        {
            _titleSize = GameSettings.TitleFont.MeasureString(GameSettings.GameName);
            positionY = GameSettings.YDistanceAroundTitle;
            Vector2 position = new Vector2(GameSettings.WINDOWWIDTH / 2 - _titleSize.X / 2, positionY);
            spriteBatch.DrawString(GameSettings.TitleFont, GameSettings.GameName, position, Color.ForestGreen);
        }
        private void DrawGameOver(SpriteBatch spriteBatch)
        {
            _youDiedTextSize = GameSettings.ArialFont.MeasureString(GameSettings.YouDiedText);
            positionY += (int)_titleSize.Y;
            Vector2 position = new Vector2((int)(GameSettings.WINDOWWIDTH/2 -  _youDiedTextSize.X / 2), positionY);
            spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.YouDiedText, position, Color.Red);
        }
        private void DrawRestartInstructions(SpriteBatch spriteBatch)
        {
            _restartTextSize = GameSettings.ArialFont.MeasureString(GameSettings.HowToRestartText);
            positionY += (int)(_youDiedTextSize.Y + GameSettings.YDistanceBetweenText);
            Vector2 position = new Vector2((int)(GameSettings.WINDOWWIDTH / 2 - _restartTextSize.X / 2), positionY);
            spriteBatch.DrawString(GameSettings.ArialFont,GameSettings.HowToRestartText, position, Color.White);
        }
        private void DrawCurrentPlayerHighScore(SpriteBatch spriteBatch)
        {
            _currentPlayerHighScoreTextSize = GameSettings.ArialFont.MeasureString(GameSettings.CurrentPlayerHighScoreText);
            positionY += (int)(_restartTextSize.Y + GameSettings.YDistanceBetweenText);
            Vector2 position = new Vector2((int)(GameSettings.WINDOWWIDTH / 2 - _currentPlayerHighScoreTextSize.X / 2), positionY);
            spriteBatch.DrawString(GameSettings.ArialFont,$"{GameSettings.CurrentPlayerHighScoreText} {GameSettings.CurrentHighScore}", position, Color.White);
        }
        private void DrawTextBoxAndTable(SpriteBatch spriteBatch)
        {
            Vector2 textSize = GameSettings.ArialFont.MeasureString("Enter your name:");
            if (_enteringName == true)
            {                
                positionY += (int)(_currentPlayerHighScoreTextSize.Y + GameSettings.YDistanceBetweenText);
                Vector2 position = new Vector2((int)(GameSettings.WINDOWWIDTH/2 - textSize.X/2) - 100, positionY);
                spriteBatch.DrawString(GameSettings.ArialFont, "Enter your name: ", position, Color.White);
                _nameTextBox.Draw(spriteBatch);
            }
            _highscoreTable.Draw(spriteBatch, textSize, positionY);
        }
        #endregion
        public override void Initialize()
        {
            int spriteIndex = 7; 
            Point spriteSize = new Point(100, 100); 
            Vector2 spritePosition = new Vector2(
                GameSettings.WINDOWWIDTH / 2 - spriteSize.X / 2,  
                35 
            );
        
            _gameOverSprite = new SpriteSheet(
                GameSettings.PlayerBulletsTexture,  
                GameSettings.PlayerBulletsRows,      
                GameSettings.PlayerBulletsColumns,   
                spritePosition,
                spriteSize,
                spriteIndex,  
                0  
            );
            _highscoreTable.Initialize();
            if (_highscoreTable.IsHighScore(GameSettings.CurrentHighScore))
            {
                _enteringName = true;
            }
            if(_enteringName == true)
            {
                _nameTextBox = new SimplifiedTextBox(new Point(250, 305), new Point(200, 30), Color.ForestGreen, GameSettings.ArialFont);
        
                // Automatically give it focus when it appears
                _nameTextBox.HasKeyboardFocus = true;
            }    
        }

        public override void LoadContent(ContentManager content)
        {
        }
        
        public override void Update(GameTime gameTime)
        {
            if (UserInput.IsKeyRelease(Keys.R) && !_nameTextBox.HasKeyboardFocus)
            {
                GameSettings.CurrentHighScore = 0;
                GameSettings.time = 0;
                GameSettings.CurrentSong = GameSettings.PlaySong;
                MediaPlayer.Play(GameSettings.CurrentSong);
                _enteringName = false;
                _scoreSubmitted = false;
                GameSettings.PLayScreen = new PlayScreen();
                GameSettings.ActiveScreen = GameSettings.PLayScreen;
                GameSettings.ActiveScreen.Initialize();
            }

            if (_enteringName == true && _scoreSubmitted == false)
            {
                _nameTextBox.UpdateLogic();

                if (UserInput.IsKeyRelease(Keys.Enter) && !string.IsNullOrWhiteSpace(_nameTextBox.Text))
                {
                    _highscoreTable.AddScore(_nameTextBox, GameSettings.CurrentHighScore);
                    _scoreSubmitted = true;
                    _enteringName = false;
                }
            }
        }
    }
}
