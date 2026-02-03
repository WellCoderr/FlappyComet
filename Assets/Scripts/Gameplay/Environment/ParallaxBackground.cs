using FlappyComet.Core.Data;
using FlappyComet.Core.Interfaces;
using UnityEngine;

namespace FlappyComet.Gameplay.Environment
{
    public class ParallaxBackground : MonoBehaviour
    {
        [SerializeField] private float _scrollSpeed = 0.5f;
        [SerializeField] private float _repeatWidth = 20f;

        private IGameStateService _gameStateService;
        private Vector3 _startPosition;
        private bool _isScrolling;

        public void Construct(IGameStateService gameStateService)
        {
            _gameStateService = gameStateService;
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
            _startPosition = transform.position;
        }

        private void Update()
        {
            if (!_isScrolling) return;

            transform.Translate(Vector3.left * _scrollSpeed * Time.deltaTime);

            if (transform.position.x < _startPosition.x - _repeatWidth)
            {
                transform.position = _startPosition;
            }
        }

        private void HandleStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                    _isScrolling = true;
                    break;
                case GameState.Menu:
                    _isScrolling = false;
                    transform.position = _startPosition;
                    break;
                case GameState.GameOver:
                case GameState.Paused:
                    _isScrolling = false;
                    break;
            }
        }
    }
}
