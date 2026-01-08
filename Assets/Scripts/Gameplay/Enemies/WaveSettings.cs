using UnityEngine;

namespace ZombieSurvivors.Gameplay.Spawning
{
    [CreateAssetMenu(fileName = "WaveSettings", menuName = "Gameplay/Wave Settings")]
    public class WaveSettings : ScriptableObject
    {
        public GameObject EnemyPrefab;
        public float BaseSpawnInterval = 2f; 
        public float MinimumSpawnInterval = 0.2f; 
        public float DifficultyInterval = 10f; 
        public float SpawnRadius = 15f; 
    }
}