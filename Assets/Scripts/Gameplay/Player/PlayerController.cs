using FlappyComet.Core.Data;
using FlappyComet.Core.Interfaces;
using UnityEngine;
using VContainer;

namespace FlappyComet.Gameplay.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private TrailRenderer _trailRenderer;
        [SerializeField] private ParticleSystem _deathParticles;
        [SerializeField] private LayerMask _obstacleLayer;

        private IInputService _inputService;
        private IGameStateService _gameStateService;
        private GameConfig _config;

        private Rigidbody2D _rb;
        private bool _isAlive;
        private bool _canFly;
        private bool _isLifting;
        private Vector3 _startPosition;
        private Quaternion _startRotation;

        [Inject]
        public void Construct(IInputService inputService, IGameStateService gameStateService, GameConfig config)
        {
            _inputService = inputService;
            _gameStateService = gameStateService;
            _config = config;
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _startPosition = transform.position;
            _startRotation = transform.rotation;
        }

        private void OnEnable()
        {
            if (_inputService != null)
            {
                _inputService.OnFlyStarted += HandleFlyStarted;
                _inputService.OnFlyStopped += HandleFlyStopped;
            }

            if (_gameStateService != null)
            {
                _gameStateService.OnStateChanged += HandleStateChanged;
            }
        }

        private void OnDisable()
        {
            if (_inputService != null)
            {
                _inputService.OnFlyStarted -= HandleFlyStarted;
                _inputService.OnFlyStopped -= HandleFlyStopped;
            }

            if (_gameStateService != null)
            {
                _gameStateService.OnStateChanged -= HandleStateChanged;
            }
        }

        private void Start()
        {
            SetupForMenu();
        }

        private void Update()
        {
            if (!_isAlive || !_canFly) return;

            ApplyMovement();
            UpdateRotation();
        }

        private void HandleFlyStarted()
        {
            if (!_isAlive || !_canFly) return;
            _isLifting = true;
        }

        private void HandleFlyStopped()
        {
            _isLifting = false;
        }

        private void ApplyMovement()
        {
            // Constant horizontal speed
            _rb.linearVelocityX = _config.movementSpeed;

            // Linear vertical movement - smooth transition between rise and fall
            float targetVelocityY;
            if (_isLifting)
            {
                targetVelocityY = _config.riseSpeed;
            }
            else
            {
                targetVelocityY = -_config.fallSpeed;
            }

            // Smoothly interpolate to target velocity for fluid movement
            _rb.linearVelocityY = Mathf.Lerp(_rb.linearVelocityY, targetVelocityY, Time.deltaTime * _config.verticalSmoothing);
        }

        private void UpdateRotation()
        {
            // Rotate based on vertical velocity
            float velocityRatio = _rb.linearVelocityY / Mathf.Max(_config.riseSpeed, _config.fallSpeed);
            float targetAngle = velocityRatio * _config.maxFlapRotation;
            targetAngle = Mathf.Clamp(targetAngle, _config.maxFallRotation, _config.maxFlapRotation);

            float currentAngle = transform.eulerAngles.z;
            if (currentAngle > 180) currentAngle -= 360;

            float newAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * _config.rotationSpeed);
            transform.rotation = Quaternion.Euler(0, 0, newAngle);
        }

        private void HandleStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Menu:
                    SetupForMenu();
                    break;
                case GameState.Playing:
                    SetupForPlaying();
                    break;
                case GameState.GameOver:
                    SetupForGameOver();
                    break;
            }
        }

        private void SetupForMenu()
        {
            _isAlive = true;
            _canFly = false;
            _isLifting = false;
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.linearVelocity = Vector2.zero;
            transform.position = _startPosition;
            transform.rotation = _startRotation;

            if (_trailRenderer != null)
            {
                _trailRenderer.Clear();
            }
        }

        private void SetupForPlaying()
        {
            _isAlive = true;
            _canFly = true;
            _isLifting = false;
            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.gravityScale = 0f; // Disable gravity - we control velocity directly
            _rb.linearVelocity = Vector2.zero;
            transform.position = _startPosition;
            transform.rotation = _startRotation;

            if (_trailRenderer != null)
            {
                _trailRenderer.Clear();
            }
        }

        private void SetupForGameOver()
        {
            _canFly = false;
            _isLifting = false;
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.linearVelocity = Vector2.zero;
        }

        private void Die()
        {
            if (!_isAlive) return;

            _isAlive = false;
            Debug.Log("PlayerController.Die() called");

            if (_deathParticles != null)
            {
                _deathParticles.Play();
            }

            if (_gameStateService != null)
            {
                Debug.Log("PlayerController: Calling GameOver()");
                _gameStateService.GameOver();
            }
            else
            {
                Debug.LogError("PlayerController: _gameStateService is NULL!");
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            Debug.Log($"OnCollisionEnter2D: {collision.gameObject.name}, tag: {collision.gameObject.tag}");
            if (collision.gameObject.CompareTag("Obstacle"))
            {
                Die();
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log($"OnTriggerEnter2D: {other.gameObject.name}, tag: {other.gameObject.tag}");
            if (other.CompareTag("Obstacle"))
            {
                Die();
            }
        }
    }
}
