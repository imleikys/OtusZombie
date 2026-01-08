using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

namespace ZombieSurvivors.UI
{
    public class PauseView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TextMeshProUGUI _bestResultText;
        [SerializeField] private Button _resumeBtn;
        [SerializeField] private Button _quitBtn;

        public void Show(int bestLvl, float bestTime, Action onResume, Action onQuit)
        {
            _panel.SetActive(true);
            _bestResultText.text = $"Record: Lvl {bestLvl} | Time {bestTime:F0}s";

            _resumeBtn.onClick.RemoveAllListeners();
            _quitBtn.onClick.RemoveAllListeners();

            _resumeBtn.onClick.AddListener(() => onResume?.Invoke());
            _quitBtn.onClick.AddListener(() => onQuit?.Invoke());
        }

        public void Hide()
        {
            _panel.SetActive(false);
            _resumeBtn.onClick.RemoveAllListeners();
            _quitBtn.onClick.RemoveAllListeners();
        }
    }
}