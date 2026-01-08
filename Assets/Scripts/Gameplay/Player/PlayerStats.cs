using System;
using UnityEngine;
using ZombieSurvivors.Gameplay.Upgrades;

namespace ZombieSurvivors.Gameplay.Player
{
    public class PlayerStats : MonoBehaviour
    {
        public event Action OnDeath;
        public event Action<float, float> OnHealthChanged;
        public event Action<int, int> OnExperienceChanged;
        public event Action<int> OnLevelChanged;

        [Header("Health Settings")]
        [SerializeField] private float _maxHealth = 100f;
        private float _currentHealth;

        [Header("Experience Settings")]
        private int _currentXP = 0;
        private int _xpToNextLevel = 10;
        private int _currentLevel = 1;

        public float CurrentHealth => _currentHealth;
        public float MaxHealth => _maxHealth;
        public int CurrentXP => _currentXP;
        public int XPToNextLevel => _xpToNextLevel;
        public int CurrentLevel => _currentLevel;

        public event Action<float> OnMoveSpeedChanged;
        public event Action<float> OnFireRateChanged;
        public event Action<float> OnDamageChanged;
        public event Action<float> OnExpRadiusChanged;

        private void Awake()
        {
            _currentHealth = _maxHealth;
        }

        public void TakeDamage(float amount)
        {
            if (_currentHealth <= 0) return; 

            _currentHealth = Mathf.Max(0, _currentHealth - amount);
            OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
            
            StopAllCoroutines();

            if (_currentHealth <= 0) Die();
        }

        public void AddExperience(int amount)
        {
            _currentXP += amount;

            while (_currentXP >= _xpToNextLevel)
            {
                LevelUp();
            }

            OnExperienceChanged?.Invoke(_currentXP, _xpToNextLevel);
        }

        private void LevelUp()
        {
            _currentXP -= _xpToNextLevel;
            _currentLevel++;
            _xpToNextLevel = Mathf.RoundToInt(_xpToNextLevel * 1.2f);

            OnLevelChanged?.Invoke(_currentLevel);
            Debug.Log($"<color=green>Level Up! Current Level: {_currentLevel}</color>");
        }

        public void UpgradeStat(UpgradeType type, float value)
        {
            switch (type)
            {
                case UpgradeType.MoveSpeed:
                    OnMoveSpeedChanged?.Invoke(value);
                    break;
                case UpgradeType.MaxHealth:
                    _maxHealth += value;
                    _currentHealth += value;
                    OnHealthChanged?.Invoke(_currentHealth, _maxHealth);
                    break;
                case UpgradeType.FireRate:
                    OnFireRateChanged?.Invoke(value);
                    break;
                case UpgradeType.Damage:
                    OnDamageChanged?.Invoke(value);
                    break;
                case UpgradeType.ExpRadius:
                    OnExpRadiusChanged?.Invoke(value);
                    break;
            }
            Debug.Log($"Upgrade Applied: {type} +{value}");
        }

        private void Die()
        {
            Debug.Log("<color=red>Player Perished!</color>");
            OnDeath?.Invoke();
        }
    }
}