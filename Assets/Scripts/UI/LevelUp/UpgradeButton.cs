using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using ZombieSurvivors.Gameplay.Upgrades;

namespace ZombieSurvivors.UI
{
    public class UpgradeButton : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI _titleText;
        [SerializeField] private TextMeshProUGUI _descriptionText;
        [SerializeField] private Image _iconImage;
        [SerializeField] private Button _button;

        private Action _onClickedAction;

        private void Awake()
        {
            _button.onClick.AddListener(OnButtonClick);
        }

        public void Setup(UpgradeData data, Action onClicked)
        {
            _titleText.text = data.Title;
            _descriptionText.text = data.Description;
            
            if (_iconImage != null)
                _iconImage.sprite = data.Icon;

            _onClickedAction = onClicked;
        }

        private void OnButtonClick()
        {
            _onClickedAction?.Invoke();
        }

        private void OnDestroy()
        {
            _button.onClick.RemoveAllListeners();
        }
    }
}