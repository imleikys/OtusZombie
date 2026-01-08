using UnityEngine;
using UnityEngine.InputSystem;
using System;

namespace ZombieSurvivors.Core.Input
{
    [CreateAssetMenu(fileName = "InputReader", menuName = "ZombieSurvivors/InputReader")]
    public class InputReader : ScriptableObject, GameInput.IPlayerActions, IDisposable
    {
        private GameInput _gameInput;
        public event Action OnPausePressed;
        public event Action<Vector2> MoveEvent = delegate { };

        private void OnEnable()
        {
            if (_gameInput == null)
            {
                _gameInput = new GameInput();
                _gameInput.Player.SetCallbacks(this);
            }
            _gameInput.Player.Enable();
        }

        public void OnPause(InputAction.CallbackContext context)
        {
            if (context.phase == InputActionPhase.Performed)
            {
                OnPausePressed?.Invoke();
            }
        }

        public void OnMove(InputAction.CallbackContext context)
        {
            MoveEvent.Invoke(context.ReadValue<Vector2>());
        }

        public void OnShoot(InputAction.CallbackContext context) { }

        private void OnDisable() => DisableInput();
        public void Dispose() => DisableInput();

        private void DisableInput()
        {
            if (_gameInput != null)
            {
                _gameInput.Player.Disable();
            }
        }
    }
}