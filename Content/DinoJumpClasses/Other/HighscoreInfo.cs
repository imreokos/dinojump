using System;

namespace DoodleJump.Content.DinoJumpClasses.Other
{
    public class HighscoreInfo
    {
        public string Name { get; set; }
        public int HighScore { get; set; }
        public DateTime Date { get; set; }
        public HighscoreInfo(string name, int highScore, DateTime date)
        {
            Name = name;
            HighScore = highScore;
            Date = date;
        }

    }
}
