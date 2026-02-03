using FlappyComet.Core.Data;
using FlappyComet.Core.Interfaces;
using TMPro;
using UnityEngine;
using VContainer;

namespace FlappyComet.UI
{
    public class GameHUD : MonoBehaviour
    {
        [SerializeField] private GameObject _hudPanel;
        [SerializeField] private TMP_Text _scoreText;

        private IScoreService _scoreService;
        private IGameStateService _gameStateService;

        private bool _isSubscribed;

        [Inject]
        public void Construct(IScoreService scoreService, IGameStateService gameStateService)
        {
            _scoreService = scoreService;
            _gameStateService = gameStateService;

            Subscribe();
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            // Don't unsubscribe here - we need to receive events even when panel is hidden
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (_isSubscribed) return;

            if (_scoreService != null)
            {
                _scoreService.OnScoreChanged += UpdateScore;
            }

            if (_gameStateService != null)
            {
                _gameStateService.OnStateChanged += HandleStateChanged;
            }

            if (_scoreService != null && _gameStateService != null)
            {
                _isSubscribed = true;
            }
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed) return;

            if (_scoreService != null)
            {
                _scoreService.OnScoreChanged -= UpdateScore;
            }

            if (_gameStateService != null)
            {
                _gameStateService.OnStateChanged -= HandleStateChanged;
            }

            _isSubscribed = false;
        }

        private void Start()
        {
            UpdateScore(0);
            Hide();
        }

        private void HandleStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                    Show();
                    UpdateScore(_scoreService?.CurrentScore ?? 0);
                    break;
                case GameState.Menu:
                case GameState.GameOver:
                    Hide();
                    break;
            }
        }

        private void UpdateScore(int score)
        {
            if (_scoreText != null)
            {
                _scoreText.text = score.ToString();
            }
        }

        private void Show()
        {
            if (_hudPanel != null)
            {
                _hudPanel.SetActive(true);
            }
        }

        private void Hide()
        {
            if (_hudPanel != null)
            {
                _hudPanel.SetActive(false);
            }
        }
    }
}
