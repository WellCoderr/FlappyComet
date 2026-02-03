using System;
using FlappyComet.Core.Interfaces;
using UnityEngine;

namespace FlappyComet.Core.Services
{
    public class ScoreService : IScoreService
    {
        private const string HighScoreKey = "FlappyComet_HighScore";

        public int CurrentScore { get; private set; }
        public int HighScore { get; private set; }

        public event Action<int> OnScoreChanged;
        public event Action<int> OnHighScoreChanged;

        public ScoreService()
        {
            HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        }

        public void AddScore(int amount = 1)
        {
            CurrentScore += amount;
            OnScoreChanged?.Invoke(CurrentScore);

            if (CurrentScore > HighScore)
            {
                HighScore = CurrentScore;
                PlayerPrefs.SetInt(HighScoreKey, HighScore);
                PlayerPrefs.Save();
                OnHighScoreChanged?.Invoke(HighScore);
            }
        }

        public void ResetScore()
        {
            CurrentScore = 0;
            OnScoreChanged?.Invoke(CurrentScore);
        }
    }
}
