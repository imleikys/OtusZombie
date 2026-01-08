using System;
using UnityEngine;
using Zenject;
using ZombieSurvivors.Gameplay.Player;
using ZombieSurvivors.Infrastructure.SaveLoad;

namespace ZombieSurvivors.Infrastructure.States
{
    public class GameStateMachine : IInitializable
    {
        public event Action<GameState> OnStateChanged;
        public GameState CurrentState { get; private set; }
        private readonly SaveService _saveService;
        private readonly PlayerStats _stats;

        public GameStateMachine(SaveService saveService, PlayerStats stats)
        {
            _saveService = saveService;
            _stats = stats;
        }
        public void Initialize()
        {
            SetState(GameState.Gameplay);
        }

        public void SetState(GameState newState)
        {
            if (CurrentState == newState) return;

            if (newState == GameState.Pause)
            {
                if (CurrentState == GameState.LevelUp || CurrentState == GameState.GameOver)
                {
                    return; 
                }
            }

            CurrentState = newState;

            Time.timeScale = (newState == GameState.Gameplay) ? 1f : 0f;
            OnStateChanged?.Invoke(newState);
        }
    }
}