using DoodleJump.Content.DinoJumpClasses.PD1;
using DoodleJump.Content.DinoJumpClasses.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace DoodleJump.Content.DinoJumpClasses
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            _graphics.PreferredBackBufferWidth = GameSettings.WINDOWWIDTH;
            _graphics.PreferredBackBufferHeight = GameSettings.WINDOWHEIGHT;
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            


            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            GameSettings.StartScreen = new StartScreen();
            GameSettings.StartScreen.LoadContent(Content);

            GameSettings.PLayScreen = new PlayScreen();
            GameSettings.PLayScreen.LoadContent(Content);
            
            GameSettings.GameOverScreen = new GameOverScreen();
            GameSettings.GameOverScreen.LoadContent(Content);

            GameSettings.ActiveScreen = GameSettings.StartScreen;
            GameSettings.ActiveScreen.Initialize();

            GameSettings.StartGameOverSong = Content.Load<Song>("Audio/startsong");
            GameSettings.PlaySong = Content.Load<Song>("Audio/gamemusicmix");
            
            GameSettings.CurrentSong = GameSettings.StartGameOverSong;
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Volume = GameSettings.SongVolume;
            MediaPlayer.Play(GameSettings.CurrentSong);

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            UserInput.Update();
            GameSettings.ActiveScreen.Update(gameTime);
            

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();
            GameSettings.ActiveScreen.Draw(_spriteBatch);
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
