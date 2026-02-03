using FlappyComet.Core.Data;
using FlappyComet.Core.Interfaces;
using UnityEngine;

namespace FlappyComet.Gameplay.Environment
{
    public class AutoScroller : MonoBehaviour
    {
        [SerializeField] private float _scrollSpeed = 2f;
        [SerializeField] private float _resetPositionX = 20f;
        [SerializeField] private float _startPositionX = -20f;

        private IGameStateService _gameStateService;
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

        private void Update()
        {
            if (!_isScrolling) return;

            transform.Translate(Vector3.left * _scrollSpeed * Time.deltaTime);

            if (transform.position.x <= _startPositionX)
            {
                Vector3 pos = transform.position;
                pos.x = _resetPositionX;
                transform.position = pos;
            }
        }

        private void HandleStateChanged(GameState state)
        {
            _isScrolling = state == GameState.Playing;
        }
    }
}
