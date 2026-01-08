using System;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuView : MonoBehaviour
{
    [Header("Buttons")]
    [SerializeField] private Button _startButton;
    [SerializeField] private Button _exitButton;

    public event Action OnStartClicked;
    public event Action OnExitClicked;

    private void Start()
    {
        _startButton.onClick.AddListener(() => OnStartClicked?.Invoke());
        _exitButton.onClick.AddListener(() => OnExitClicked?.Invoke());
    }

    private void OnDestroy()
    {
        _startButton.onClick.RemoveAllListeners();
        _exitButton.onClick.RemoveAllListeners();
    }
}