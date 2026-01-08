using UnityEngine;
using ZombieSurvivors.Gameplay.Player;

namespace ZombieSurvivors.Gameplay.Enemies
{
    public class EnemyTouchDamage : MonoBehaviour
    {
        [SerializeField] private float _damage = 10f;
        [SerializeField] private float _damageInterval = 1f; 

        private float _timer;
        private PlayerStats _playerStats;
        private bool _isTouchingPlayer;

        private void Update()
        {
            if (!_isTouchingPlayer || _playerStats == null) return;

            _timer += Time.deltaTime;

            if (_timer >= _damageInterval)
            {
                _playerStats.TakeDamage(_damage);
                _timer = 0;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                _isTouchingPlayer = true;
                if (_playerStats == null)
                    _playerStats = other.GetComponent<PlayerStats>();
                
                _playerStats.TakeDamage(_damage);
                _timer = 0; 
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                _isTouchingPlayer = false;
                _timer = 0;
            }
        }
    }
}