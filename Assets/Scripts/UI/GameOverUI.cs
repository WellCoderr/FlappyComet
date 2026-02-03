using FlappyComet.Core.Data;
using FlappyComet.Core.Interfaces;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace FlappyComet.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameObject _gameOverPanel;
        [SerializeField] private CanvasGroup _canvasGroup;
        [SerializeField] private Button _restartButton;
        [SerializeField] private Button _menuButton;
        [SerializeField] private TMP_Text _finalScoreText;
        [SerializeField] private TMP_Text _highScoreText;
        [SerializeField] private GameObject _newHighScoreLabel;

        private IGameStateService _gameStateService;
        private IScoreService _scoreService;
        private GameConfig _config;

        private bool _canRestart;
        private bool _isSubscribed;

        [Inject]
        public void Construct(IGameStateService gameStateService, IScoreService scoreService, GameConfig config)
        {
            _gameStateService = gameStateService;
            _scoreService = scoreService;
            _config = config;

            Subscribe();
        }

        private void OnEnable()
        {
            if (_restartButton != null)
            {
                _restartButton.onClick.AddListener(OnRestartClicked);
            }

            if (_menuButton != null)
            {
                _menuButton.onClick.AddListener(OnMenuClicked);
            }

            // Subscribe if Construct was already called
            Subscribe();
        }

        private void OnDisable()
        {
            if (_restartButton != null)
            {
                _restartButton.onClick.RemoveListener(OnRestartClicked);
            }

            if (_menuButton != null)
            {
                _menuButton.onClick.RemoveListener(OnMenuClicked);
            }

            // Don't unsubscribe here - we need to receive events even when panel is hidden
            // Unsubscribe only happens in OnDestroy
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (_isSubscribed || _gameStateService == null) return;

            _gameStateService.OnStateChanged += HandleStateChanged;
            _isSubscribed = true;
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed || _gameStateService == null) return;

            _gameStateService.OnStateChanged -= HandleStateChanged;
            _isSubscribed = false;
        }

        private void Start()
        {
            Hide();
        }

        private void OnRestartClicked()
        {
            if (!_canRestart) return;

            _scoreService?.ResetScore();
            _gameStateService?.RestartGame();
        }

        private void OnMenuClicked()
        {
            if (!_canRestart) return;

            _scoreService?.ResetScore();
            _gameStateService?.SetMenu();
        }

        private void HandleStateChanged(GameState state)
        {
            Debug.Log($"GameOverUI.HandleStateChanged: {state}");
            if (state == GameState.GameOver)
            {
                Show();
            }
            else
            {
                Hide();
            }
        }

        private void Show()
        {
            Debug.Log("GameOverUI.Show() called");

            // Use CanvasGroup for visibility (keeps object active for events)
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 1f;
                _canvasGroup.interactable = true;
                _canvasGroup.blocksRaycasts = true;
                Debug.Log("GameOverUI: Panel shown via CanvasGroup");
            }
            else if (_gameOverPanel != null)
            {
                _gameOverPanel.SetActive(true);
                Debug.Log("GameOverUI: Panel shown via SetActive");
            }

            int currentScore = _scoreService?.CurrentScore ?? 0;
            int highScore = _scoreService?.HighScore ?? 0;
            bool isNewHighScore = currentScore >= highScore && currentScore > 0;

            if (_finalScoreText != null)
            {
                _finalScoreText.text = $"Score: {currentScore}";
            }

            if (_highScoreText != null)
            {
                _highScoreText.text = $"Best: {highScore}";
            }

            if (_newHighScoreLabel != null)
            {
                _newHighScoreLabel.SetActive(isNewHighScore);
            }

            _canRestart = false;
            Invoke(nameof(EnableRestart), _config?.gameOverDelay ?? 0.5f);
        }

        private void EnableRestart()
        {
            _canRestart = true;
        }

        private void Hide()
        {
            // Use CanvasGroup for visibility (keeps object active for events)
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = 0f;
                _canvasGroup.interactable = false;
                _canvasGroup.blocksRaycasts = false;
            }
            else if (_gameOverPanel != null)
            {
                _gameOverPanel.SetActive(false);
            }

            CancelInvoke(nameof(EnableRestart));
        }
    }
}
