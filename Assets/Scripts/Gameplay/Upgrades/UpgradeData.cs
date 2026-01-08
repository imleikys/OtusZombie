using UnityEngine;

namespace ZombieSurvivors.Gameplay.Upgrades
{
    [CreateAssetMenu(fileName = "NewUpgrade", menuName = "Gameplay/Upgrade")]
    public class UpgradeData : ScriptableObject
    {
        public string Title;          
        [TextArea] public string Description; 
        public Sprite Icon;           
        public float Value;           
        public UpgradeType Type;      
    }

    public enum UpgradeType
    {
        MoveSpeed,
        FireRate,
        MaxHealth,
        Damage,
        ExpRadius
    }
}