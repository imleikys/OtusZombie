using UnityEngine;
using Zenject;

namespace ZombieSurvivors.Gameplay.Enemies
{
    [RequireComponent(typeof(CharacterController))]
    public class EnemyAI : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 3f;
        
        private CharacterController _controller;
        private Transform _playerTransform;

        [Inject]
        public void Construct([Inject(Id = "Player")] Transform playerTransform)
        {
            _playerTransform = playerTransform;
        }

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (_playerTransform == null) return;

            MoveTowardsPlayer();
        }

        private void MoveTowardsPlayer()
        {
            Vector3 direction = (_playerTransform.position - transform.position).normalized;
            direction.y = 0;

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.forward = direction;
                
                _controller.Move(direction * _moveSpeed * Time.deltaTime);
            }

            if (!_controller.isGrounded)
            {
                _controller.Move(Vector3.down * 9.81f * Time.deltaTime);
            }
        }
    }
}