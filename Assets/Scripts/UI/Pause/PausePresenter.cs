using System;
using Zenject;
using UnityEngine.SceneManagement;
using ZombieSurvivors.Core.Input;
using ZombieSurvivors.Infrastructure.States;
using ZombieSurvivors.Infrastructure.SaveLoad;
using UnityEngine;
using ZombieSurvivors.Gameplay.Player;

namespace ZombieSurvivors.UI
{
    public class PausePresenter : IInitializable, IDisposable
    {
        private readonly PauseView _view;
        private readonly GameStateMachine _stateMachine;
        private readonly InputReader _input;
        private readonly SaveService _saveService;
        private readonly PlayerStats _stats;

        public PausePresenter(
            PauseView view,
            GameStateMachine stateMachine,
            InputReader input,
            SaveService saveService,
            PlayerStats stats)
        {
            _view = view;
            _stateMachine = stateMachine;
            _input = input;
            _saveService = saveService;
            _stats = stats;
        }

        public void Initialize()
        {
            _input.OnPausePressed += TogglePause;
        }

        public void Dispose()
        {
            _input.OnPausePressed -= TogglePause;
        }

        private void TogglePause()
        {
            if (_stateMachine.CurrentState == GameState.LevelUp ||
                _stateMachine.CurrentState == GameState.GameOver)
            {
                return;
            }

            if (_stateMachine.CurrentState == GameState.Gameplay)
            {
                _stateMachine.SetState(GameState.Pause);

                _view.Show(
                    _stats.CurrentLevel,
                    Time.timeSinceLevelLoad,
                    Resume,     
                    QuitToMenu  
                );
            }
            else if (_stateMachine.CurrentState == GameState.Pause)
            {
                Resume();
            }
        }

        private void Resume()
        {
            _view.Hide(); 
            _stateMachine.SetState(GameState.Gameplay); 
        }

        private void QuitToMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }
}