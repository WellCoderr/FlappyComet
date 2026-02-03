using FlappyComet.Core.Data;
using FlappyComet.Core.Interfaces;
using FlappyComet.Core.Services;
using FlappyComet.Gameplay.Obstacles;
using FlappyComet.Gameplay.Player;
using FlappyComet.UI;
using UnityEngine;

namespace FlappyComet.Bootstrap
{
    [DefaultExecutionOrder(-100)]
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private GameConfig _config;

        [Header("Gameplay")]
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private ObstacleSpawner _obstacleSpawner;

        [Header("UI")]
        [SerializeField] private MainMenuUI _mainMenuUI;
        [SerializeField] private GameHUD _gameHUD;
        [SerializeField] private GameOverUI _gameOverUI;

        private IGameStateService _gameStateService;
        private IScoreService _scoreService;
        private IInputService _inputService;

        private void Awake()
        {
            InitializeServices();
            InjectDependencies();
        }

        private void Start()
        {
            _inputService.Enable();
            _gameStateService.SetMenu();
        }

        private void OnDestroy()
        {
            _inputService?.Disable();

            if (_inputService is System.IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        private void InitializeServices()
        {
            _gameStateService = new GameStateService();
            _scoreService = new ScoreService();
            _inputService = new InputService();
        }

        private void InjectDependencies()
        {
            // Gameplay
            if (_playerController != null)
            {
                _playerController.Construct(_inputService, _gameStateService, _config);
            }

            if (_obstacleSpawner != null)
            {
                _obstacleSpawner.Construct(_gameStateService, _scoreService, _config);
            }

            // UI
            if (_mainMenuUI != null)
            {
                _mainMenuUI.Construct(_gameStateService, _scoreService);
            }

            if (_gameHUD != null)
            {
                _gameHUD.Construct(_scoreService, _gameStateService);
            }

            if (_gameOverUI != null)
            {
                _gameOverUI.Construct(_gameStateService, _scoreService, _config);
            }
        }
    }
}
