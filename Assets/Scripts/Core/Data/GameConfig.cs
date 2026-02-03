using UnityEngine;

namespace FlappyComet.Core.Data
{
    [CreateAssetMenu(fileName = "GameConfig", menuName = "FlappyComet/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        [Header("Player Movement")]
        [Tooltip("Horizontal movement speed")]
        public float movementSpeed = 4f;

        [Tooltip("Vertical speed when rising (holding input)")]
        public float riseSpeed = 4f;

        [Tooltip("Vertical speed when falling (not holding input)")]
        public float fallSpeed = 2f;

        [Tooltip("How quickly vertical velocity changes (higher = snappier, lower = smoother)")]
        public float verticalSmoothing = 8f;

        [Header("Player Rotation")]
        [Tooltip("Rotation speed")]
        public float rotationSpeed = 5f;

        [Tooltip("Maximum rotation angle when falling (negative)")]
        public float maxFallRotation = -15f;

        [Tooltip("Maximum rotation angle when rising (positive)")]
        public float maxFlapRotation = 15f;

        [Header("Obstacles")]
        [Tooltip("Time between obstacle spawns")]
        public float spawnInterval = 1.8f;

        [Tooltip("Horizontal speed of obstacles")]
        public float obstacleSpeed = 4f;

        [Tooltip("Vertical gap between top and bottom obstacles")]
        public float gapSize = 3.5f;

        [Tooltip("Minimum Y position for asteroid spawn")]
        public float minGapY = -6f;

        [Tooltip("Maximum Y position for asteroid spawn")]
        public float maxGapY = 6f;

        [Tooltip("X position where obstacles spawn")]
        public float spawnX = 16f;

        [Tooltip("X position where obstacles are destroyed")]
        public float despawnX = -16f;

        [Header("Object Pool")]
        [Tooltip("Initial pool size for obstacles")]
        public int obstaclePoolSize = 10;

        [Header("Bounds")]
        [Tooltip("Upper bound Y position")]
        public float upperBoundY = 8.5f;

        [Tooltip("Lower bound Y position")]
        public float lowerBoundY = -8.5f;

        [Header("Game Feel")]
        [Tooltip("Delay before allowing restart after game over")]
        public float gameOverDelay = 0.5f;

        [Tooltip("Time scale during pause")]
        public float pauseTimeScale = 0f;
    }
}
