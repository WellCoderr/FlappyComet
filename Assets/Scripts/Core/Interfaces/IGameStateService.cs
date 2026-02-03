using System;
using FlappyComet.Core.Data;

namespace FlappyComet.Core.Interfaces
{
    public interface IGameStateService
    {
        GameState CurrentState { get; }
        event Action<GameState> OnStateChanged;

        void SetMenu();
        void StartGame();
        void PauseGame();
        void ResumeGame();
        void GameOver();
        void RestartGame();
    }
}
