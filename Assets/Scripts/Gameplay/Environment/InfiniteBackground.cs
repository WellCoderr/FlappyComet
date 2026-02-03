using UnityEngine;

namespace FlappyComet.Gameplay.Environment
{
    /// <summary>
    /// Creates an infinite scrolling background by using multiple sprite copies
    /// that reposition themselves as the camera moves.
    /// </summary>
    public class InfiniteBackground : MonoBehaviour
    {
        [SerializeField] private Transform _cameraTransform;
        [SerializeField] private float _parallaxFactor = 0.5f; // 0 = static, 1 = moves with camera

        private float _spriteWidth;
        private Vector3 _lastCameraPosition;
        private Transform[] _backgroundParts;

        private void Start()
        {
            if (_cameraTransform == null)
            {
                _cameraTransform = Camera.main?.transform;
            }

            if (_cameraTransform != null)
            {
                _lastCameraPosition = _cameraTransform.position;
            }

            // Get sprite width
            var spriteRenderer = GetComponent<SpriteRenderer>();
            if (spriteRenderer != null && spriteRenderer.sprite != null)
            {
                _spriteWidth = spriteRenderer.sprite.bounds.size.x * transform.localScale.x;

                // Create two additional copies for seamless looping
                CreateBackgroundCopies(spriteRenderer);
            }
        }

        private void CreateBackgroundCopies(SpriteRenderer original)
        {
            _backgroundParts = new Transform[3];
            _backgroundParts[0] = transform; // Original (center)

            // Create left copy
            var leftCopy = new GameObject("Background_Left");
            leftCopy.transform.parent = transform.parent;
            leftCopy.transform.position = transform.position - new Vector3(_spriteWidth, 0, 0);
            leftCopy.transform.localScale = transform.localScale;
            var leftRenderer = leftCopy.AddComponent<SpriteRenderer>();
            CopySpriteRenderer(original, leftRenderer);
            _backgroundParts[1] = leftCopy.transform;

            // Create right copy
            var rightCopy = new GameObject("Background_Right");
            rightCopy.transform.parent = transform.parent;
            rightCopy.transform.position = transform.position + new Vector3(_spriteWidth, 0, 0);
            rightCopy.transform.localScale = transform.localScale;
            var rightRenderer = rightCopy.AddComponent<SpriteRenderer>();
            CopySpriteRenderer(original, rightRenderer);
            _backgroundParts[2] = rightCopy.transform;
        }

        private void CopySpriteRenderer(SpriteRenderer source, SpriteRenderer dest)
        {
            dest.sprite = source.sprite;
            dest.color = source.color;
            dest.sortingLayerID = source.sortingLayerID;
            dest.sortingOrder = source.sortingOrder;
        }

        private void LateUpdate()
        {
            if (_cameraTransform == null || _backgroundParts == null) return;

            // Calculate camera movement
            Vector3 cameraDelta = _cameraTransform.position - _lastCameraPosition;
            _lastCameraPosition = _cameraTransform.position;

            // Move background with parallax effect
            float parallaxMovement = cameraDelta.x * (1 - _parallaxFactor);
            foreach (var part in _backgroundParts)
            {
                if (part != null)
                {
                    part.position += new Vector3(parallaxMovement, 0, 0);
                }
            }

            // Reposition parts that go off screen
            RepositionParts();
        }

        private void RepositionParts()
        {
            float cameraX = _cameraTransform.position.x;

            foreach (var part in _backgroundParts)
            {
                if (part == null) continue;

                float partX = part.position.x;

                // If part is too far left, move it to the right
                if (partX < cameraX - _spriteWidth * 1.5f)
                {
                    part.position += new Vector3(_spriteWidth * 3, 0, 0);
                }
                // If part is too far right, move it to the left
                else if (partX > cameraX + _spriteWidth * 1.5f)
                {
                    part.position -= new Vector3(_spriteWidth * 3, 0, 0);
                }
            }
        }
    }
}
