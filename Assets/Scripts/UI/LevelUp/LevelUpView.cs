using UnityEngine;
using System;
using System.Collections.Generic;
using ZombieSurvivors.Gameplay.Upgrades;

namespace ZombieSurvivors.UI
{
    public class LevelUpView : MonoBehaviour
    {
        [SerializeField] private GameObject _content; 
        [SerializeField] private UpgradeButton[] _buttons;

        public void Show(List<UpgradeData> options, Action<UpgradeData> onSelected)
        {
            _content.SetActive(true);
            Time.timeScale = 0; 

            for (int i = 0; i < _buttons.Length; i++)
            {
                var data = options[i];
                _buttons[i].Setup(data, () => {
                    Hide();
                    onSelected?.Invoke(data);
                });
            }
        }

        public void Hide()
        {
            _content.SetActive(false);
            Time.timeScale = 1;
        }
    }
}