using UnityEngine;

namespace FlappyComet.Gameplay.Environment
{
    public class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private float _offsetX = 3f;
        [SerializeField] private float _smoothSpeed = 5f;

        private Vector3 _initialPosition;

        public void SetTarget(Transform target)
        {
            _target = target;
        }

        private void Start()
        {
            _initialPosition = transform.position;
        }

        private void LateUpdate()
        {
            if (_target == null) return;

            Vector3 targetPosition = new Vector3(
                _target.position.x + _offsetX,
                _initialPosition.y,
                _initialPosition.z
            );

            transform.position = Vector3.Lerp(transform.position, targetPosition, _smoothSpeed * Time.deltaTime);
        }

        public void ResetPosition()
        {
            transform.position = _initialPosition;
        }
    }
}
