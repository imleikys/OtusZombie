using Zenject;
using ZombieSurvivors.Gameplay.Player;
using System.Collections.Generic;
using System.Linq;
using ZombieSurvivors.Gameplay.Upgrades;
using ZombieSurvivors.Infrastructure.States;

namespace ZombieSurvivors.UI
{
    public class LevelUpPresenter : IInitializable
    {
        private readonly LevelUpView _view;
        private readonly PlayerStats _stats;
        private readonly List<UpgradeData> _allUpgrades;
        private readonly GameStateMachine _stateMachine;

        public LevelUpPresenter(LevelUpView view, PlayerStats stats, List<UpgradeData> upgrades, GameStateMachine stateMachine)
        {
            _view = view;
            _stats = stats;
            _allUpgrades = upgrades;
            _stateMachine = stateMachine;
        }

        public void Initialize()
        {
            _stats.OnLevelChanged += HandleLevelUp;
        }

        private void HandleLevelUp(int level)
        {
            _stateMachine.SetState(GameState.LevelUp);

            var options = _allUpgrades.OrderBy(x => UnityEngine.Random.value).Take(3).ToList();
            _view.Show(options, ApplyUpgrade);
        }

        private void ApplyUpgrade(UpgradeData upgrade)
        {
            UnityEngine.Debug.Log($"Applied: {upgrade.Title}");
            _stats.UpgradeStat(upgrade.Type, upgrade.Value);

            _view.Hide();
            _stateMachine.SetState(GameState.Gameplay);
        }

        private void OnLevelUpReached()
        {
            _stateMachine.SetState(GameState.LevelUp);
        }

        private void OnUpgradeSelected()
        {
            _view.Hide();
            _stateMachine.SetState(GameState.Gameplay);
        }
    }
}