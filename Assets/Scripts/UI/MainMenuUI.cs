using FlappyComet.Core.Data;
using FlappyComet.Core.Interfaces;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace FlappyComet.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [SerializeField] private GameObject _menuPanel;
        [SerializeField] private Button _playButton;
        [SerializeField] private TMP_Text _highScoreText;
        [SerializeField] private TMP_Text _titleText;

        private IGameStateService _gameStateService;
        private IScoreService _scoreService;

        private bool _isSubscribed;

        [Inject]
        public void Construct(IGameStateService gameStateService, IScoreService scoreService)
        {
            _gameStateService = gameStateService;
            _scoreService = scoreService;

            Subscribe();
            UpdateHighScore(_scoreService?.HighScore ?? 0);
        }

        private void OnEnable()
        {
            if (_playButton != null)
            {
                _playButton.onClick.AddListener(OnPlayClicked);
            }

            Subscribe();
        }

        private void OnDisable()
        {
            if (_playButton != null)
            {
                _playButton.onClick.RemoveListener(OnPlayClicked);
            }

            // Don't unsubscribe here - we need to receive events even when panel is hidden
        }

        private void OnDestroy()
        {
            Unsubscribe();
        }

        private void Subscribe()
        {
            if (_isSubscribed) return;

            if (_gameStateService != null)
            {
                _gameStateService.OnStateChanged += HandleStateChanged;
            }

            if (_scoreService != null)
            {
                _scoreService.OnHighScoreChanged += UpdateHighScore;
            }

            if (_gameStateService != null && _scoreService != null)
            {
                _isSubscribed = true;
            }
        }

        private void Unsubscribe()
        {
            if (!_isSubscribed) return;

            if (_gameStateService != null)
            {
                _gameStateService.OnStateChanged -= HandleStateChanged;
            }

            if (_scoreService != null)
            {
                _scoreService.OnHighScoreChanged -= UpdateHighScore;
            }

            _isSubscribed = false;
        }

        private void Start()
        {
            UpdateHighScore(_scoreService?.HighScore ?? 0);
            Show();
        }

        private void OnPlayClicked()
        {
            _gameStateService?.StartGame();
        }

        private void HandleStateChanged(GameState state)
        {
            if (state == GameState.Menu)
            {
                Show();
            }
            else
            {
                Hide();
            }
        }

        private void UpdateHighScore(int score)
        {
            if (_highScoreText != null)
            {
                _highScoreText.text = $"Best: {score}";
            }
        }

        private void Show()
        {
            if (_menuPanel != null)
            {
                _menuPanel.SetActive(true);
            }
        }

        private void Hide()
        {
            if (_menuPanel != null)
            {
                _menuPanel.SetActive(false);
            }
        }
    }
}
