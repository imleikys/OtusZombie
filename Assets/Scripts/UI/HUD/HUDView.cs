using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ZombieSurvivors.UI
{
    public class HUDView : MonoBehaviour
    {
        [SerializeField] private Slider _hpSlider;
        [SerializeField] private Slider _xpSlider;
        [SerializeField] private TextMeshProUGUI _levelText;

        public void SetHealth(float normalizedValue) => _hpSlider.value = normalizedValue;
        public void SetExperience(float normalizedValue) => _xpSlider.value = normalizedValue;
        public void SetLevel(int level) => _levelText.text = $"LEVEL: {level}";
    }
}