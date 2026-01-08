using UnityEngine;

namespace ZombieSurvivors.Gameplay.Enemies
{
    public class LootDropper : MonoBehaviour
    {
        [SerializeField] private GameObject _gemPrefab;

        public void DropLoot()
        {
            if (_gemPrefab != null)
            {
                Instantiate(_gemPrefab, transform.position, Quaternion.identity);
            }
        }
    }
}