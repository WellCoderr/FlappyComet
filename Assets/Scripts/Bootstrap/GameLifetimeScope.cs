using FlappyComet.Core.Data;
using FlappyComet.Core.Interfaces;
using FlappyComet.Core.Services;
using FlappyComet.Gameplay.Obstacles;
using FlappyComet.Gameplay.Player;
using FlappyComet.UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace FlappyComet.Bootstrap
{
    public class GameLifetimeScope : LifetimeScope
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

        protected override void Configure(IContainerBuilder builder)
        {
            // Register configuration
            builder.RegisterInstance(_config);

            // Register services as singletons
            builder.Register<GameStateService>(Lifetime.Singleton).As<IGameStateService>();
            builder.Register<ScoreService>(Lifetime.Singleton).As<IScoreService>();
            builder.Register<InputService>(Lifetime.Singleton).As<IInputService>().As<System.IDisposable>();

            // Register gameplay components
            builder.RegisterComponent(_playerController);
            builder.RegisterComponent(_obstacleSpawner);

            // Register UI components
            builder.RegisterComponent(_mainMenuUI);
            builder.RegisterComponent(_gameHUD);
            builder.RegisterComponent(_gameOverUI);

            // Register entry point for initialization
            builder.RegisterEntryPoint<GameEntryPoint>();
        }
    }
}
