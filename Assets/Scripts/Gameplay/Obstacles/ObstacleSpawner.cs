using FlappyComet.Core.Data;
using FlappyComet.Core.Interfaces;
using UnityEngine;
using VContainer;

namespace FlappyComet.Gameplay.Obstacles
{
    public class ObstacleSpawner : MonoBehaviour
    {
        [SerializeField] private Obstacle _obstaclePrefab;
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private float _spawnIntervalVariance = 0.5f;
        [SerializeField] private float _spawnOffsetX = 15f; // How far right of camera to spawn

        private IGameStateService _gameStateService;
        private IScoreService _scoreService;
        private GameConfig _config;

        private ObstaclePool _pool;
        private float _spawnTimer;
        private float _currentSpawnInterval;
        private bool _isSpawning;

        [Inject]
        public void Construct(IGameStateService gameStateService, IScoreService scoreService, GameConfig config)
        {
            _gameStateService = gameStateService;
            _scoreService = scoreService;
            _config = config;
        }

        private void OnEnable()
        {
            if (_gameStateService != null)
            {
                _gameStateService.OnStateChanged += HandleStateChanged;
            }
        }

        private void OnDisable()
        {
            if (_gameStateService != null)
            {
                _gameStateService.OnStateChanged -= HandleStateChanged;
            }
        }

        private void Start()
        {
            _pool = new ObstaclePool(_obstaclePrefab, transform, _config.obstaclePoolSize);

            // Auto-find camera if not set
            if (_cameraTransform == null)
            {
                _cameraTransform = Camera.main?.transform;
            }
        }

        private void Update()
        {
            if (!_isSpawning) return;

            _spawnTimer += Time.deltaTime;

            if (_spawnTimer >= _currentSpawnInterval)
            {
                SpawnObstacle();
                _spawnTimer = 0f;
                // Randomize next spawn interval
                _currentSpawnInterval = _config.spawnInterval + Random.Range(-_spawnIntervalVariance, _spawnIntervalVariance);
            }
        }

        private void HandleStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Menu:
                    StopSpawning();
                    ClearAllObstacles();
                    break;
                case GameState.Playing:
                    if (!_isSpawning)
                    {
                        StartSpawning();
                    }
                    break;
                case GameState.GameOver:
                    StopSpawning();
                    break;
            }
        }

        private void StartSpawning()
        {
            ClearAllObstacles();
            _currentSpawnInterval = _config.spawnInterval + Random.Range(-_spawnIntervalVariance, _spawnIntervalVariance);
            _spawnTimer = _currentSpawnInterval * 0.7f; // Start with shorter delay for first asteroid
            _isSpawning = true;
        }

        private void StopSpawning()
        {
            _isSpawning = false;
        }

        private void ClearAllObstacles()
        {
            _pool?.ReturnAll();
        }

        private void SpawnObstacle()
        {
            var obstacle = _pool.Get();

            // Random Y position within full bounds
            float spawnY = Random.Range(_config.minGapY, _config.maxGapY);

            // Spawn relative to camera position (right side of screen)
            float spawnX = _cameraTransform != null
                ? _cameraTransform.position.x + _spawnOffsetX
                : _config.spawnX;

            // Despawn when far behind camera
            float despawnX = _cameraTransform != null
                ? _cameraTransform.position.x - 20f
                : _config.despawnX;

            obstacle.transform.position = new Vector3(spawnX, spawnY, 0);
            obstacle.Initialize(_config.obstacleSpeed, despawnX, spawnY);

            obstacle.OnExitScreen += HandleObstacleExit;
        }

        private void HandleObstacleExit(Obstacle obstacle)
        {
            obstacle.OnExitScreen -= HandleObstacleExit;
            _pool.Return(obstacle);
            _scoreService?.AddScore();
        }
    }
}
