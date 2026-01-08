using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace ZombieSurvivors.UI
{
    public class GameOverView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TextMeshProUGUI _statsText;
        [SerializeField] private Button _restartBtn;
        [SerializeField] private Button _menuBtn;

        public void Show(int level, float time, Action onRestart, Action onMenu)
        {
            _panel.SetActive(true);
            _statsText.text = $"You survived: {time:F0}s\nReached Level: {level}";

            _restartBtn.onClick.RemoveAllListeners();
            _menuBtn.onClick.RemoveAllListeners();

            _restartBtn.onClick.AddListener(() => onRestart?.Invoke());
            _menuBtn.onClick.AddListener(() => onMenu?.Invoke());
        }

        public void Hide() => _panel.SetActive(false);
    }
}