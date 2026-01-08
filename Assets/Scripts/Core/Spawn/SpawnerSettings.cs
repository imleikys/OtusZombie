using UnityEngine;

namespace ZombieSurvivors.Core.Spawn
{
    [CreateAssetMenu(fileName = "SpawnerSettings", menuName = "ZombieSurvivors/SpawnerSettings")]
    public class SpawnerSettings : ScriptableObject
    {
        public GameObject EnemyPrefab;
        public float SpawnInterval = 2f;
        public float SpawnRadius = 20f; // Радиус за пределами камеры
    }
}