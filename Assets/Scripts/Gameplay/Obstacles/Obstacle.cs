using System;
using UnityEngine;

namespace FlappyComet.Gameplay.Obstacles
{
    public class Obstacle : MonoBehaviour
    {
        private float _speed;
        private bool _isActive;
        private Transform _cameraTransform;
        private float _despawnBehindCamera = 20f;

        public event Action<Obstacle> OnExitScreen;

        private void Awake()
        {
            _cameraTransform = Camera.main?.transform;
        }

        public void Initialize(float speed, float despawnX, float spawnY)
        {
            _speed = speed;
            _isActive = true;

            transform.position = new Vector3(transform.position.x, spawnY, 0);
            gameObject.SetActive(true);
        }

        public void Deactivate()
        {
            _isActive = false;
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!_isActive) return;

            transform.Translate(Vector3.left * _speed * Time.deltaTime);

            // Check if far behind camera
            if (_cameraTransform != null)
            {
                if (transform.position.x < _cameraTransform.position.x - _despawnBehindCamera)
                {
                    OnExitScreen?.Invoke(this);
                }
            }
        }
    }
}
