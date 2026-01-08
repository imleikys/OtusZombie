using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;
using ZombieSurvivors.Core.Input;
using ZombieSurvivors.Infrastructure.States; 


namespace ZombieSurvivors.Gameplay.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _rotationSpeed = 15f;

        private CharacterController _characterController;
        private Vector2 _inputDirection;
        private UnityEngine.Camera _mainCamera;
        [Inject] private PlayerStats _stats;
        [Inject] private GameStateMachine _stateMachine;
        [Inject] private InputReader _inputReader;
        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            _mainCamera = UnityEngine.Camera.main;
        }

        void Start()
        {
            _stats.OnMoveSpeedChanged += (bonus) => _moveSpeed += bonus;
        }

        public void SetMoveDirection(Vector2 direction) => _inputDirection = direction;

        private void Update()
        {
            if (_stateMachine.CurrentState != GameState.Gameplay) return;
            Move();
            RotateTowardsMouse();
        }

        private void Move()
        {
            Vector3 direction = new Vector3(_inputDirection.x, 0, _inputDirection.y);
            if (direction.magnitude > 0.1f)
            {
                _characterController.Move(direction * _moveSpeed * Time.deltaTime);
            }

            if (!_characterController.isGrounded)
            {
                _characterController.Move(Vector3.down * 9.81f * Time.deltaTime);
            }
        }

        private void HandleSpeedUpgrade(float bonus)
        {
            _moveSpeed += bonus; 
        }

        private void RotateTowardsMouse()
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = _mainCamera.ScreenPointToRay(mousePosition);

            UnityEngine.Plane groundPlane = new UnityEngine.Plane(Vector3.up, transform.position);

            if (groundPlane.Raycast(ray, out float rayDistance))
            {
                Vector3 lookPoint = ray.GetPoint(rayDistance);
                Vector3 lookDirection = (lookPoint - transform.position).normalized;
                lookDirection.y = 0;

                if (lookDirection.magnitude > 0.01f)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
                }
            }
        }
    }
}