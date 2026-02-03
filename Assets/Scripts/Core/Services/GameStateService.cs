using System;
using FlappyComet.Core.Data;
using FlappyComet.Core.Interfaces;

namespace FlappyComet.Core.Services
{
    public class GameStateService : IGameStateService
    {
        public GameState CurrentState { get; private set; } = GameState.Menu;
        public event Action<GameState> OnStateChanged;

        public void SetMenu()
        {
            SetState(GameState.Menu, forceEvent: true);
        }

        public void StartGame()
        {
            SetState(GameState.Playing);
        }

        public void PauseGame()
        {
            if (CurrentState == GameState.Playing)
            {
                SetState(GameState.Paused);
            }
        }

        public void ResumeGame()
        {
            if (CurrentState == GameState.Paused)
            {
                SetState(GameState.Playing);
            }
        }

        public void GameOver()
        {
            if (CurrentState == GameState.Playing)
            {
                SetState(GameState.GameOver);
            }
        }

        public void RestartGame()
        {
            SetState(GameState.Playing);
        }

        private void SetState(GameState newState, bool forceEvent = false)
        {
            if (CurrentState == newState && !forceEvent) return;

            CurrentState = newState;
            OnStateChanged?.Invoke(CurrentState);
        }
    }
}
