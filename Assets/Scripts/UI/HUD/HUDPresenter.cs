using System;
using Zenject;
using ZombieSurvivors.Gameplay.Player;

namespace ZombieSurvivors.UI
{
    public class HUDPresenter : IInitializable, IDisposable
    {
        private readonly HUDView _view;
        private readonly PlayerStats _stats;

        public HUDPresenter(HUDView view, PlayerStats stats)
        {
            _view = view;
            _stats = stats;
        }

        public void Initialize()
        {
            _stats.OnHealthChanged += OnHealthChanged;
            _stats.OnExperienceChanged += OnExperienceChanged;

            _stats.OnLevelChanged += OnLevelChanged;
            _view.SetLevel(_stats.CurrentLevel);

            OnHealthChanged(_stats.CurrentHealth, _stats.MaxHealth);
            OnExperienceChanged(_stats.CurrentXP, _stats.XPToNextLevel);
        }

        public void Dispose()
        {
            _stats.OnHealthChanged -= OnHealthChanged;
            _stats.OnExperienceChanged -= OnExperienceChanged;
        }

        private void OnHealthChanged(float current, float max)
            => _view.SetHealth(current / max);

        private void OnExperienceChanged(int current, int target)
            => _view.SetExperience((float)current / target);

        private void OnLevelChanged(int newLevel)
        {
            _view.SetLevel(newLevel);
        }
    }
}