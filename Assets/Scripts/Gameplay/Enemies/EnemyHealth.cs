using UnityEngine;
using ZombieSurvivors.Gameplay.Combat;

namespace ZombieSurvivors.Gameplay.Enemies
{
    public class EnemyHealth : MonoBehaviour, IDamageable
    {
        [SerializeField] private float _health = 10f;

        public void TakeDamage(float amount)
        {
            _health -= amount;
                        
            if (_health <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            if (TryGetComponent(out LootDropper dropper))
            {
                dropper.DropLoot();
            }
            Destroy(gameObject);
        }
    }
}