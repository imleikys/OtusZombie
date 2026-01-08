using UnityEngine;
using Zenject;
using ZombieSurvivors.Core.Spawn;

namespace ZombieSurvivors.Gameplay.Enemies
{
    public class EnemySpawner : ITickable
    {
        private readonly SpawnerSettings _settings;
        private readonly Transform _playerTransform;
        private readonly Transform _enemyContainer;
        private readonly DiContainer _container;
        
        private float _timer;

        public EnemySpawner(
            SpawnerSettings settings, 
            [Inject(Id = "Player")] Transform playerTransform, 
            [Inject(Id = "EnemyContainer")] Transform enemyContainer,
            DiContainer container) 
        {
            _settings = settings;
            _playerTransform = playerTransform;
            _enemyContainer = enemyContainer;
            _container = container;
        }

        public void Tick()
        {
            _timer += Time.deltaTime;
            if (_timer >= _settings.SpawnInterval)
            {
                Spawn();
                _timer = 0;
            }
        }

        private void Spawn()
        {
            Vector2 randomCircle = Random.insideUnitCircle.normalized * _settings.SpawnRadius;
            Vector3 spawnPosition = _playerTransform.position + new Vector3(randomCircle.x, 0, randomCircle.y);
            _container.InstantiatePrefab(_settings.EnemyPrefab, spawnPosition, Quaternion.identity, _enemyContainer);
        }
    }
}