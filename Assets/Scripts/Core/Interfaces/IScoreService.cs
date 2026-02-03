using System;

namespace FlappyComet.Core.Interfaces
{
    public interface IScoreService
    {
        int CurrentScore { get; }
        int HighScore { get; }
        event Action<int> OnScoreChanged;
        event Action<int> OnHighScoreChanged;

        void AddScore(int amount = 1);
        void ResetScore();
    }
}
