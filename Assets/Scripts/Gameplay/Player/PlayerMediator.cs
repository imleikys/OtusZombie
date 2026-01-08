using System;
using UnityEngine;
using Zenject;
using ZombieSurvivors.Core.Input;
using ZombieSurvivors.Gameplay.Player;
namespace Scripts.Gameplay.Player
{
    public class PlayerMediator : IInitializable, IDisposable
    {
        private readonly InputReader _inputReader;
        private readonly PlayerMovement _movement;

        public PlayerMediator(InputReader inputReader, PlayerMovement movement)
        {
            _inputReader = inputReader;
            _movement = movement;
        }

        public void Initialize()
        {
            _inputReader.MoveEvent += OnMove;
        }

        public void Dispose()
        {
            _inputReader.MoveEvent -= OnMove;
        }

        private void OnMove(Vector2 direction)
        {
            _movement.SetMoveDirection(direction);
        }
    }
}