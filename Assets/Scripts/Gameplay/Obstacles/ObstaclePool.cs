using System.Collections.Generic;
using UnityEngine;

namespace FlappyComet.Gameplay.Obstacles
{
    public class ObstaclePool
    {
        private readonly Obstacle _prefab;
        private readonly Transform _parent;
        private readonly Queue<Obstacle> _available = new();
        private readonly List<Obstacle> _active = new();

        public IReadOnlyList<Obstacle> ActiveObstacles => _active;

        public ObstaclePool(Obstacle prefab, Transform parent, int initialSize)
        {
            _prefab = prefab;
            _parent = parent;

            for (int i = 0; i < initialSize; i++)
            {
                CreateObstacle();
            }
        }

        public Obstacle Get()
        {
            Obstacle obstacle;

            if (_available.Count > 0)
            {
                obstacle = _available.Dequeue();
            }
            else
            {
                obstacle = CreateObstacle();
            }

            _active.Add(obstacle);
            return obstacle;
        }

        public void Return(Obstacle obstacle)
        {
            obstacle.Deactivate();
            _active.Remove(obstacle);
            _available.Enqueue(obstacle);
        }

        public void ReturnAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                Return(_active[i]);
            }
        }

        private Obstacle CreateObstacle()
        {
            var obstacle = Object.Instantiate(_prefab, _parent);
            obstacle.Deactivate();
            _available.Enqueue(obstacle);
            return obstacle;
        }
    }
}
