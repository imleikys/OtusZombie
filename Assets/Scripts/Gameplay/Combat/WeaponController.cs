using UnityEngine;
using Zenject;
using ZombieSurvivors.Gameplay.Player;
using ZombieSurvivors.Infrastructure.States;

namespace ZombieSurvivors.Gameplay.Combat
{
    public class WeaponController : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private Projectile _projectilePrefab;
        [SerializeField] private float _fireRate = 2f;
        [SerializeField] private Transform _firePoint;
        [SerializeField] private Transform _projectileContainer;
        [Inject] private PlayerStats _stats;
        [Inject] private GameStateMachine _stateMachine;
        private float _nextFireTime;

        private void Start()
        {
            _stats.OnFireRateChanged += (bonus) => _fireRate += bonus;
        }
        private void Update()
        {
            if (_stateMachine.CurrentState != GameState.Gameplay)
                return;
            if (Time.time >= _nextFireTime)
            {
                ShootForward();
                _nextFireTime = Time.time + 1f / _fireRate;
            }
        }

        private void ShootForward()
        {
            if (_projectilePrefab == null || _firePoint == null) return;
            var projectile = Instantiate(_projectilePrefab, _firePoint.position, transform.rotation, _projectileContainer);

            projectile.SetDirection(transform.forward);
        }
    }
}