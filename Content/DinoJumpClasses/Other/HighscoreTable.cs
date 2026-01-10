using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using DoodleJump.Content.DinoJumpClasses.PD1;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace DoodleJump.Content.DinoJumpClasses.Other
{
    public class HighscoreTable
    {
        List <HighscoreInfo> _highscoreList { get; set; } = new List <HighscoreInfo>();
        bool _scoreAdded = false;
        string relativePath = @"info.csv";
       

        public void Initialize()
        {
            if (!File.Exists(relativePath))
            {
                File.Create(relativePath).Dispose();
            }
            ReadHighScores();
            SortAndTrim();
        }

        private void ReadHighScores()
        {
            _highscoreList.Clear();
            try
            {
                using (StreamReader sr = new StreamReader(relativePath))
                {
                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        HighscoreInfo info = JsonSerializer.Deserialize<HighscoreInfo>(line);
                        _highscoreList.Add(info);
                    }
                }
            }
            catch (Exception)
            {
                Debug.WriteLine("the file could not be read");
            }


        }
        public void AddScore(SimplifiedTextBox playernameTextBox, int highScore)
        {
            //if (_scoreAdded == true) return;
            SortAndTrim();
            int scoreValue = highScore;
            if (!IsHighScore(scoreValue)) return;
            var newScore = new HighscoreInfo(playernameTextBox.Text, scoreValue, DateTime.Now);
            _highscoreList.Add(newScore);
            SortAndTrim();
            Save();
            _scoreAdded = true;
        }

        public void Update(GameTime gameTime)
        {
            
        }


        public bool IsHighScore(int score)
        {
            return _highscoreList.Count < GameSettings.MaxHighScores || score > _highscoreList.Last().HighScore;
        }

        private void SortAndTrim()
        {
            _highscoreList = _highscoreList.OrderByDescending(h => h.HighScore).Take(GameSettings.MaxHighScores).ToList();
        }
        private void Save()
        {
            using (StreamWriter sw = new StreamWriter(relativePath,false))
            {
                foreach (var score in _highscoreList)
                {
                    sw.WriteLine(JsonSerializer.Serialize(score));
                }
            }
        }

        public void Draw(SpriteBatch spriteBatch, Vector2 lastTextSize, int positionY )
        {
            Vector2 headerTextSize = GameSettings.ArialFont.MeasureString(GameSettings.HighScoreHeaderText);
            positionY += (int)(lastTextSize.Y + GameSettings.YDistanceBetweenText);
            Vector2 startPosition = new Vector2((int)(GameSettings.WINDOWWIDTH / 2 - headerTextSize.X / 2), positionY);

            spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.HighScoreHeaderText, startPosition, Color.White);

            positionY += (int)(headerTextSize.Y + GameSettings.YdisctanceBetweenTableText);
            Vector2 position = new Vector2 ((int)(GameSettings.WINDOWWIDTH / 2), (int)(startPosition.Y + GameSettings.YDistanceBetweenText));
            //position.Y += GameSettings.YDistanceBetweenText;
            spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.TableTextRank, new Vector2(GameSettings.XRank, position.Y), Color.White);
            spriteBatch.DrawString(GameSettings.ArialFont,GameSettings.TableTextName, new Vector2(GameSettings.XName, position.Y), Color.White);
            spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.TableTextScore, new Vector2(GameSettings.XScore, position.Y), Color.White);
            spriteBatch.DrawString(GameSettings.ArialFont, GameSettings.TableTextDate, new Vector2(GameSettings.XDate, position.Y), Color.White);
            position.Y += GameSettings.YDistanceBetweenText;

            for (int i=0; i< _highscoreList.Count; i++)
            {
                var score = _highscoreList[i];
                //string line = $"{i + 1,2}." + $"{score.Name,-14}" + $"{score.HighScore,9}" + $"{score.Date:yyyy-MM-dd}";
                spriteBatch.DrawString(GameSettings.ArialFont, $"{i+1}", new Vector2(GameSettings.XRank,(int) position.Y), Color.White);
                spriteBatch.DrawString(GameSettings.ArialFont, score.Name, new Vector2(GameSettings.XName, (int)position.Y), Color.White);
                spriteBatch.DrawString(GameSettings.ArialFont, score.HighScore.ToString(), new Vector2(GameSettings.XScore,(int) position.Y), Color.White);
                spriteBatch.DrawString(GameSettings.ArialFont, score.Date.ToString("yyyy-MM-dd"), new Vector2(GameSettings.XDate,(int)position.Y), Color.White);
                position.Y += GameSettings.YdisctanceBetweenTableText;
            }
        }
    }
}
