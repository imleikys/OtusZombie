using System;
using Zenject;
using UnityEngine;

public class MainMenuPresenter : IInitializable, IDisposable
{
    private readonly MainMenuView _view;
    private readonly ISceneLoader _sceneLoader;

    public MainMenuPresenter(MainMenuView view, ISceneLoader sceneLoader)
    {
        _view = view;
        _sceneLoader = sceneLoader;
    }

    public void Initialize()
    {
        _view.OnStartClicked += HandleStartClicked;
        _view.OnExitClicked += HandleExitClicked;
        
        Debug.Log("[MainMenuPresenter] Initialized");
    }

    public void Dispose()
    {
        _view.OnStartClicked -= HandleStartClicked;
        _view.OnExitClicked -= HandleExitClicked;
    }

    private void HandleStartClicked()
    {
        Debug.Log("Start Game Clicked!");
        _sceneLoader.LoadSceneAsync("MainGame");
    }

    private void HandleExitClicked()
    {
        Application.Quit();
    }
}