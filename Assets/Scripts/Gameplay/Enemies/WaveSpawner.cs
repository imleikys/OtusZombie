using UnityEngine;
using Zenject;
using ZombieSurvivors.Infrastructure.States;

namespace ZombieSurvivors.Gameplay.Spawning
{
    public class WaveSpawner : ITickable
    {
        private readonly WaveSettings _settings;
        private readonly Transform _playerTransform;
        private readonly DiContainer _container;

        private float _currentInterval;
        private float _lastSpawnTime;
        private float _difficultyTimer;
        [Inject] private GameStateMachine _stateMachine;

        public WaveSpawner(
            WaveSettings settings, 
            [Inject(Id = "Player")] Transform playerTransform, 
            DiContainer container,
            GameStateMachine stateMachine) 
        {
            _settings = settings;
            _playerTransform = playerTransform;
            _container = container;
            _stateMachine = stateMachine; 
            _currentInterval = _settings.BaseSpawnInterval;
        }

        public void Tick()
        {
            if (_stateMachine.CurrentState != GameState.Gameplay)
                return;

            if (_playerTransform == null) return;

            _difficultyTimer += Time.deltaTime;
            if (_difficultyTimer >= _settings.DifficultyInterval)
            {
                _difficultyTimer = 0;
                _currentInterval = Mathf.Max(_settings.MinimumSpawnInterval, _currentInterval * 0.9f);
            }

            if (Time.time >= _lastSpawnTime + _currentInterval)
            {
                SpawnEnemy();
                _lastSpawnTime = Time.time;
            }
        }

        private void SpawnEnemy()
        {
            Vector2 randomCircle = Random.insideUnitCircle.normalized * _settings.SpawnRadius;
            Vector3 spawnPos = _playerTransform.position + new Vector3(randomCircle.x, 0, randomCircle.y);

            _container.InstantiatePrefab(_settings.EnemyPrefab, spawnPos, Quaternion.identity, null);
        }
    }
}