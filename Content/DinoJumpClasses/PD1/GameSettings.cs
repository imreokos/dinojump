using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Media;

namespace DoodleJump.Content.DinoJumpClasses.PD1
{
    public static partial class GameSettings
    {
        // extra info
        public const int WINDOWWIDTH = 500;
        public const int WINDOWHEIGHT = 800;

        public static Random random { get; set; } = new Random();
        public static Vector2 gravity { get; set; } = new Vector2(0, 0.15f);
        public static float MaxScrollSpeed { get; set; } = 20f;
        public static int CurrentHighScore { get; set; }
        public static int ScoreDivision { get; set; } = 4; // so that the numbers dont go up as fast
        public static bool AimAssistOn { get; set; } = true;
        public static Texture2D PlayScreenBackground { get; set; }

        // sound (all sound effects provided by Taliesin Van Acker)
       
        public static SoundEffect JumpSoundEffect { get; set; }
        public static float JumpSoundVolume { get; set; } = 0.7f;
        public static SoundEffect BreakingPlatformSoundEffect { get; set; }
        public static float BrakingPlatformVolume { get; set; } = 0.25f;
        public static SoundEffect Dino { get; set; }
        public static float DinoVolume { get; set; } = 1f;
        public static SoundEffect CrashSoundEffect { get; set; }
        public static float CrashSoundVolume { get; set; } = 1f;
        public static Song CurrentSong { get; set; }
        public static Song StartGameOverSong { get; set; }
        public static Song PlaySong { get; set; }
        public static float SongVolume { get; set; } = 0.1f;
        

        // screens
        public static ScreenBase StartScreen;
        public static ScreenBase PLayScreen;
        public static ScreenBase GameOverScreen;
        public static ScreenBase ActiveScreen;

        public static SpriteFont TitleFont;
        public static SpriteFont ArialFont;

        // start screen info
        public static string GameName { get; set; } = "DINO JUMP";
        public static string StartGameInstruction { get; set; } = "Press Space to start the game";
        public static string ControlInstruction { get; set; } = "Use A D or ← → to move";
        public static string ShootInstruction { get; set; } = "Press Space to shoot";
        public static string AimAssistText { get; set; } = "Aim Assist: ";
        public static string AimAssistOffText { get; set; } = "Off";
        public static string AimAssistOnText { get; set; } = "On";
        public static string UseflTip { get; set; } = "TIP: mushrooms can be poisounus but the cap is buncy!";
        public static int YDistanceAroundTitle { get; set; } = 150;
        public static int YDistanceBetweenText { get; set; } = 20;

        // game over screen
        public static string YouDiedText { get; set; } = "Game Over";
        public static string HowToRestartText { get; set; } = "Press R to restart the game";
        public static string CurrentPlayerHighScoreText { get; set; } = "Your high score:";

        // player
        public static Texture2D PlayerBulletsTexture { get; set; }
        public static int PlayerBulletsRows { get; set; } = 3;
        public static int PlayerBulletsColumns { get; set; } = 3;

        public static Point PlayerSize { get; set; } = new Point(50, 50);
        public static Vector2 PlayerTopLeftPosition { get; set; } = new Vector2(220, 400);
        public static int PlayerSpriteIndex { get; set; } = 0;
        public static float PlayerRotationSpeed { get; set; } = 0;
        public static int MinSpriteIndex { get; set; } = 0;
        public static int MaxSpriteIndex { get; set; } = 1;
        public static int IdleSpriteIndex { get; set; } = 0;
        public static int AnimationDelay { get; set; } = 30;
        public static bool AnimationStopped { get; set; } = false;
        public static int CurrentAnimationDelay { get; set; } = 0;
        public static Vector2 PlayerSideSpeed { get; set; } = new Vector2(3, 0);

        public static int PlayerLeftLeg { get; set; } = (int)(PlayerTopLeftPosition.X + PlayerSize.X / 2 / 2);
        public static int PlayerRightLeg { get; set; } = (int)(PlayerTopLeftPosition.X + PlayerSize.X - PlayerSize.X / 2 / 2);

        public static int MaxYPlayerCanReach { get; set; } = 400;

        // platforms
        public static int SpaceBetweenPlatforms { get; set; } = 50;

        public static Texture2D PlatformTexture { get; set; }

        public static Point PlatformSize { get; set; } = new Point(100, 30);
        public static int PlatformRows { get; set; } = 3;
        public static int PlatformColumns { get; set; } = 1;

        public static int RegularPlatformSpriteIndex { get; set; } = 0;
        public static int BreakablePlatformSpriteIndex { get; set; } = 1;
        public static int BouncyPlatformSpriteIndex { get; set; } = 2;

        public static float PlatformRotationSpeed { get; set; } = 0;
        public static int PlatformEnemyOffsetFromSide { get; set; } = 5;
        public static int MinPlatformEnemyXPosition { get; set; } = PlatformEnemyOffsetFromSide;
        public static int MaxPlatformXPosition { get; set; } = WINDOWWIDTH - PlatformSize.X - PlatformEnemyOffsetFromSide;

        // how high the player jumps from that platform
        public static int RegularJump { get; set; } = -9;
        public static float BreakableJump { get; set; } = -6f;
        public static int BouncyJump { get; set; } = -16;

        // enemies
        public static Texture2D EnemiesTexture { get; set; }
        public static int EnemiesRows { get; set; } = 3;
        public static int EnemiesColumns { get; set; } = 1;
        public static Point EnemySize { get; set; } = new Point(100, 100);

        public const int StaticEnemySpriteIndex = 0;
        public const int BouncyEnemySpriteIndex = 1;
        public const int MovingEnemySpriteIndex = 2;

        public static int BouncyEnemyJumpBoost { get; set; } = -25;

        public static int EnemyRotationSpeed { get; set; } = 0;
        public static int MaxEnemyXPosition { get; set; } = WINDOWWIDTH - EnemySize.X - PlatformEnemyOffsetFromSide;
        public static int SpecialEnemyHeight { get; set; } = 400; // height from which enemies begin to spawn  !! is counted with HIGH SCORE !!
        public static int MinEnemyFrequency { get; set; } = 500; // 600
        public static int MaxEnemyFrequency { get; set; } = 700; // 1200
        public static int EnemySpawnOffsetHeight { get; set; } = 10;
        public static float MovingEnemySpeed { get; set; } = 3;

        // bullets
        public static int BulletSpriteIndex { get; set; } = 6;
        public static Point BulletSize { get; set; } = new Point(40, 40);
        public static int BulletSpeed { get; set; } = -14;

        // hud
        public static int HUDTopBarHeight { get; set; } = 30;
        public static int HUDTextOffsetFromTop { get; set; } = 5;
        public static float time { get; set; } = 0;

        // high scores
        public static int MaxHighScores { get; set; } = 10;
        public static string HighScoreHeaderText { get; set; } = "HIGHSCORES";
        public static string TableTextRank { get; set; } = "Rank";
        public static string TableTextName { get; set; } = "Name";
        public static string TableTextScore { get; set; } = "Score";
        public static string TableTextDate { get; set; } = "Date";
        public static int YdisctanceBetweenTableText { get; set; } = 15;
        public static int XRank { get; set; } = 80;
        public static int XName { get; set; } = 125;
        public static int XScore { get; set; } = 280;
        public static int XDate { get; set; } = 360;
        public const int MAXNAMECHARACTERS = 11;
        public static bool HadKeyboardFocus { get; set; } = false;
    }
}
