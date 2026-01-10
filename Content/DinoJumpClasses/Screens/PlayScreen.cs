using System;
using System.Collections.Generic;
using System.Linq;
using DoodleJump.Content.DinoJumpClasses.Characters;
using DoodleJump.Content.DinoJumpClasses.Other;
using DoodleJump.Content.DinoJumpClasses.PD1;
using DoodleJump.Content.DinoJumpClasses.Platforms;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace DoodleJump.Content.DinoJumpClasses.Screens
{
    internal class PlayScreen : ScreenBase
    {
        public HUD _hud { get; set; }
        public Avatar _avatar { get; set; }
        public List<PlatformBase> _platforms { get; set; } = [];
        public List<EnemyBase> _enemies { get; set; } = [];
        public List<Bullets> _bullets { get; set; } = [];

        private int _enemyFrequency { get; set; }
        private int _enemyFrameCounter { get; set; } = 0;

        public override void Initialize()
        {
            _avatar = new Avatar();
            _hud = new HUD(); 
            
            AddPlatforms();
            _enemyFrequency = 0;
        }

        public override void LoadContent(ContentManager content)
        {
            GameSettings.AvatarBulletsTexture = content.Load<Texture2D>("Graphics/sprites");
            GameSettings.PlatformTexture = content.Load<Texture2D>("Graphics/platform");
            GameSettings.EnemiesTexture = content.Load<Texture2D>("Graphics/Enemies");
            GameSettings.PlayScreenBackground = content.Load<Texture2D>("Graphics/background");
            GameSettings.JumpSoundEffect = content.Load<SoundEffect>("Audio/bar-increase-cartoon-funny-jump-384919");
            GameSettings.BreakingPlatformSoundEffect = content.Load<SoundEffect>("Audio/breakingplat2");
            GameSettings.Quack = content.Load<SoundEffect>("Audio/quack");
            
        }
        
        public override void Update(GameTime gameTime)
        {
            GameSettings.time += (float)gameTime.ElapsedGameTime.TotalSeconds;
           _avatar.Update(gameTime);
            UpdateEnemies(gameTime);
            UpdateBullets(gameTime);

            MoveAvatar();
            AddPlatforms();
            AddEnemy();

            CheckUserInput();

            PlatformAvatarCollision();
            EnemyAvatarCollision();
            EnemyBulletCollision();

            MoveEverything();
            RemoveInactives();
        }

        public override void Draw(SpriteBatch spriteBatch)
        {
            // drawing background
            Rectangle destinationRectangle = new Rectangle(0, 0, GameSettings.WINDOWWIDTH, GameSettings.WINDOWHEIGHT);
            Rectangle sourceRectangle = new Rectangle(0,0, GameSettings.PlayScreenBackground.Width, GameSettings.PlayScreenBackground.Height);
            spriteBatch.Draw(GameSettings.PlayScreenBackground, destinationRectangle, sourceRectangle, Color.White);

            foreach (PlatformBase platform in _platforms)
            {
                platform.Draw(spriteBatch);
            }
            
            foreach (Bullets bullet in _bullets)
            {
                bullet.Draw(spriteBatch);
            }

            _avatar.Draw(spriteBatch);
            foreach (EnemyBase enemy in _enemies)
            {
                enemy.Draw(spriteBatch);
            }
            _hud.Draw(spriteBatch);
            
            
        }

        #region object updates
        private void UpdateEnemies(GameTime gameTime)
        {
            foreach (EnemyBase enemy in _enemies)
            {
                if (enemy is MovingEnemy)
                    enemy.Update(gameTime);
            }
        }
        private void UpdateBullets(GameTime gameTime)
        {
            foreach (Bullets bullet in _bullets)
                bullet.Update(gameTime);
        }
        #endregion
        #region making and adding platforms
        private void AddPlatforms()
        {
            if (_platforms.Count == 0)
            {
                RegularPlatform platform = new RegularPlatform();
                platform.TopLeftPosition = new Vector2(GameSettings.WINDOWWIDTH / 2, GameSettings.WINDOWHEIGHT - 150);
                _platforms.Add(platform);
            }
            
            int y = _platforms.Min(p => (int)p.TopLeftPosition.Y)-GameSettings.SpaceBetweenPlatforms; 
            
            while ( y-GameSettings.PlatformSize.Y - GameSettings.SpaceBetweenPlatforms > -(GameSettings.EnemySize.Y*2))
            {
                int whichPlatform = GameSettings.random.Next(0, 11); // 1 - regular, 2 - breakable, 3 - bouncy
                MakingPlatform(whichPlatform, y);
                y -= GameSettings.PlatformSize.Y + GameSettings.SpaceBetweenPlatforms;
            }

        }

        private void MakingPlatform(int whichPlatform, float y)
        {
            if (whichPlatform < 7)
            {
                RegularPlatform platform = new RegularPlatform();
                platform.TopLeftPosition = new Vector2(platform.TopLeftPosition.X, y);
                _platforms.Add(platform);
            }
            else if (whichPlatform < 9)
            {
                BreakblePlatform platform = new BreakblePlatform();
                platform.TopLeftPosition = new Vector2(platform.TopLeftPosition.X, y);
                _platforms.Add(platform);
            }
            else //if (whichPlatform <= 10)
            {
                BouncyPlatform platform = new BouncyPlatform();
                platform.TopLeftPosition = new Vector2(platform.TopLeftPosition.X, y);
                _platforms.Add(platform);
            }
        }
        #endregion
        #region adding enemies

        private void AddEnemy()
        {
            if (GameSettings.CurrentHighScore < GameSettings.SpecialEnemyHeight) return;
            if (_enemyFrameCounter > _enemyFrequency)
            {
                int number = GameSettings.random.Next(11); // 0 - regular, 1 - bouncy, 3 - moving
                SpawnEnemyNotInPlatform(number);
                _enemyFrequency = GameSettings.random.Next(GameSettings.MinEnemyFrequency, GameSettings.MaxEnemyFrequency);
                _enemyFrameCounter = 0;
            }
            _enemyFrameCounter++;
        }
        private void SpawnEnemyNotInPlatform(int number)
        {
            int maxAttemps = 20;
            Vector2 topleftplatform;
            topleftplatform = new Vector2(0, - (GameSettings.EnemySize.Y + GameSettings.EnemySpawnOffsetHeight));
            for (int i = 0; i < maxAttemps; i++)
            {
                EnemyBase enemy;
                if (number < 0) // 5
                {
                    enemy = new StaticEnemy();
                }
                else if (number < 0) // 8
                {
                    enemy = new BouncyEnemy();
                }
                else { enemy = new MovingEnemy(); }
                    
                enemy.TopLeftPosition = new Vector2(enemy.TopLeftPosition.X, topleftplatform.Y);
                if (!EnemyCollidingPlatform(enemy))
                {
                    _enemies.Add(enemy);
                    return;
                }
            }
        }

        private bool EnemyCollidingPlatform(EnemyBase enemy)
        {
            foreach (PlatformBase platform in _platforms)
            {
                if (enemy.IsCollidingWith(platform))
                {
                    return true;
                }
            }
            return false;
        }
        #endregion
        #region check user input
        private void CheckUserInput()
        {
            if (_avatar.IsActive)
            {
                if (UserInput.IsKeyRelease(Keys.Space))
                {
                    ShootBullets();
                }
                //if (UserInput.IsKeyRelease(Keys.L))
                //{
                //    GameSettings.ActiveScreen = GameSettings.StartScreen;
                //    GameSettings.ActiveScreen.Initialize();
                //}
            }
        }
        #endregion
        #region shooting bullets
        private void ShootBullets()
        {
            GameSettings.Quack.Play(volume: GameSettings.QuackVolume, 0f, 0f);
            for (int i = _enemies.Count-1; i >= 0; i--) 
            {
                if (_enemies[i].TopLeftPosition.Y > 0)
                {
                    
                    Vector2 startPosition = new Vector2(_avatar.CenterPosition.X, _avatar.CenterPosition.Y);
                    Bullets bullet = new Bullets(startPosition);

                    if (GameSettings.HardModeOn == false)
                    {
                        Vector2 direction = new Vector2(_enemies[i].CenterPosition.X - _avatar.CenterPosition.X, _enemies[i].CenterPosition.Y - _avatar.CenterPosition.Y);
                        direction.Normalize(); direction *= -GameSettings.BulletSpeed;
                        bullet.Velocity = direction;
                    }
                    if (GameSettings.HardModeOn == true)
                    {
                        bullet.Velocity = new Vector2(0, GameSettings.BulletSpeed);
                    }
                    _bullets.Add(bullet);
                    
                }
            }
            if (_enemies.Count ==  0 || _enemies == null)
            {
                Vector2 startPosition = new Vector2(_avatar.CenterPosition.X, _avatar.CenterPosition.Y);
                Bullets bullet = new Bullets(startPosition);
                bullet.Velocity = new Vector2(0,GameSettings.BulletSpeed);
                _bullets.Add(bullet);
            }
        }
        #endregion
        #region removing incatives
        private void RemoveInactives()
        {
            for (int i= _platforms.Count-1; i>=0; i--)
            {
                if (_platforms[i].TopLeftPosition.Y >= GameSettings.WINDOWHEIGHT)
                {
                    _platforms.RemoveAt(i);
                }
            }
            for (int i = _enemies.Count - 1; i >= 0; i--)
            {
                if (_enemies[i].TopLeftPosition.Y >= GameSettings.WINDOWHEIGHT)
                {
                    _enemies.RemoveAt(i);
                }
            }
            for (int i = _bullets.Count - 1; i >= 0;i--)
            {
                if (_bullets[i].IsOutOfBounds)
                {
                    _bullets.RemoveAt(i);
                }
            }

            if (_avatar.TopLeftPosition.Y >= GameSettings.WINDOWHEIGHT)
            {
                GameOver();
            }
        }
        #endregion

        #region platform avatar collision
        private void PlatformAvatarCollision()
        {
            if (_avatar.MovingUp == false)
            {
                int avatarBottomY = (int)(_avatar.TopLeftPosition.Y + _avatar.Size.Y);
                
                for (int i = _platforms.Count - 1; i >= 0; i--)
                {
                    int platformTopY = (int)_platforms[i].TopLeftPosition.Y;
                    if (_avatar.IsCollidingWith(_platforms[i]) && avatarBottomY-5  <= platformTopY + 5)
                        if (GameSettings.AvatarRightLeg > _platforms[i].TopLeftPosition.X || GameSettings.AvatarLeftLeg < _platforms[i].TopLeftPosition.X + _platforms[i].Size.X)
                        {
                            if (_platforms[i] is RegularPlatform)
                            {
                                GameSettings.JumpSoundEffect.Play(volume: GameSettings.JumpSoundVolume, 0f, 0f);
                                _avatar.MovingUp = true;
                                _avatar.Velocity = new Vector2(_avatar.Velocity.X, GameSettings.RegularJump);
                            }
                            else if (_platforms[i] is BreakblePlatform)
                            {
                                GameSettings.BreakingPlatformSoundEffect.Play(volume: GameSettings.BrakingPlatformVolume, 0f, 0f);
                                _avatar.MovingUp = true;
                                _platforms[i].IsActive = false;
                                _platforms.RemoveAt(i);
                                _avatar.Velocity = new Vector2(_avatar.Velocity.X, GameSettings.BreakableJump);
                            }
                            else if (_platforms[i] is BouncyPlatform)
                            {
                                GameSettings.JumpSoundEffect.Play(volume: GameSettings.JumpSoundVolume, 0f, 0f);
                                _avatar.MovingUp = true;
                                _avatar.Velocity = new Vector2(_avatar.Velocity.X, GameSettings.BouncyJump);
                            }
                        }
                }
            }
            if (_avatar.Velocity.Y >= 0)
            {
                _avatar.MovingUp = false;
            }
        }
        #endregion
        #region enemy and avatar collision
        private void EnemyAvatarCollision()
        {
            
            foreach (EnemyBase enemy in _enemies)
            {
                if (_avatar.IsCollidingWith(enemy))
                {
                    
                    if (enemy is BouncyEnemy)
                    {
                        AvatarJumpsFromBread(enemy);
                    }
                    else
                    {
                        GameOver();
                    }
                }
            }
        }
        
        private void AvatarJumpsFromBread(EnemyBase enemy)
        {
            GameSettings.JumpSoundEffect.Play(volume: GameSettings.JumpSoundVolume, 0f, 0f);
            float avatarBottomY = _avatar.TopLeftPosition.Y + _avatar.Size.Y;
            if ( _avatar.MovingUp == false && avatarBottomY + 5 >= enemy.TopLeftPosition.Y - 5 )
            {
                _avatar.MovingUp = true;
                _avatar.Velocity = new Vector2(_avatar.Velocity.X, GameSettings.BouncyEnemyJumpBoost);
            }
            else
            {
                GameOver(); 
            }
        }
        #endregion
        #region enemy bullet collision
        private void EnemyBulletCollision()
        {
            for (int i = _enemies.Count-1; i>=0; i--)
            {
                for ( int j = _bullets.Count-1; j>=0; j--)
                {
                    if (_enemies[i].IsCollidingWith(_bullets[j]))
                    {
                        _enemies.RemoveAt(i);
                        _bullets.RemoveAt(j);
                        break;
                    }
                }
            }
        }
        #endregion

        #region game over
        private void GameOver()
        {
            GameSettings.CurrentSong = GameSettings.StartGameOverSong;
            MediaPlayer.Play(GameSettings.CurrentSong);
            _avatar.IsActive = false;
            GameSettings.ActiveScreen = GameSettings.GameOverScreen;
            GameSettings.ActiveScreen.Initialize();
        }
        #endregion
        //private void AnimationJump()
        //{
        //    if (_avatar.Visualization is SpriteSheetAnimations sheet)
        //    {
        //        sheet.StartOrStopAnimation();
        //    }
        //}
        #region scrolling the world
        private void MoveEverything()
        {
            
            if (_avatar.DestinationRectangle.Bottom <= GameSettings.MaxYAvatarCanReach)
            {
                float overflow = GameSettings.MaxYAvatarCanReach - _avatar.DestinationRectangle.Bottom;
                GameSettings.CurrentHighScore += (int)overflow/GameSettings.ScoreDivision;
                overflow = MathF.Min(overflow, GameSettings.MaxScrollSpeed);
                _avatar.TopLeftPosition = new Vector2(_avatar.TopLeftPosition.X, _avatar.TopLeftPosition.Y + overflow);
                ScrollWorld(overflow);
            }
        }

        private void ScrollWorld(float overflow)
        {
            foreach (PlatformBase platform in _platforms)
            {
                platform.TopLeftPosition = new Vector2(platform.TopLeftPosition.X, platform.TopLeftPosition.Y + overflow);
            }
            foreach (EnemyBase enemy in _enemies)
            {
                enemy.TopLeftPosition = new Vector2(enemy.TopLeftPosition.X, enemy.TopLeftPosition.Y + overflow);
            }
            foreach (Bullets bullet  in _bullets)
            {
                bullet.TopLeftPosition = new Vector2(bullet.TopLeftPosition.X, bullet.TopLeftPosition.Y + overflow);
            }
        }
        #endregion
        #region avatar reapearance on other side of screen
        private void MoveAvatar()
        {
            if (_avatar.CenterPosition.X > GameSettings.WINDOWWIDTH+GameSettings.AvatarSize.X/2)
            {
                _avatar.TopLeftPosition = new Vector2(0, _avatar.CenterPosition.Y);
            }
            if (_avatar.CenterPosition.X < -GameSettings.AvatarSize.X/2)
            {
                _avatar.TopLeftPosition = new Vector2(GameSettings.WINDOWWIDTH-GameSettings.AvatarSize.X/2, _avatar.CenterPosition.Y);
            }
        }
        #endregion

    }
}
