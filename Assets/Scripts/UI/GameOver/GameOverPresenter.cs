using System;
using Zenject;
using UnityEngine.SceneManagement;
using ZombieSurvivors.Gameplay.Player;
using ZombieSurvivors.Infrastructure.States;

namespace ZombieSurvivors.UI
{
    public class GameOverPresenter : IInitializable, IDisposable
    {
        private readonly GameOverView _view;
        private readonly PlayerStats _stats;
        private readonly GameStateMachine _stateMachine;

        public GameOverPresenter(GameOverView view, PlayerStats stats, GameStateMachine stateMachine)
        {
            _view = view;
            _stats = stats;
            _stateMachine = stateMachine;
        }

        public void Initialize()
        {
            _stats.OnDeath += HandleGameOver;
        }

        public void Dispose()
        {
            _stats.OnDeath -= HandleGameOver;
        }

        private void HandleGameOver()
        {
            _stateMachine.SetState(GameState.GameOver);
            
            _view.Show(
                _stats.CurrentLevel,
                UnityEngine.Time.timeSinceLevelLoad,
                RestartGame,
                QuitToMenu
            );
        }

        private void RestartGame()
        {
            UnityEngine.Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        private void QuitToMenu()
        {
            UnityEngine.Time.timeScale = 1f;
            SceneManager.LoadScene("MainMenu");
        }
    }
}