using UnityEngine;
using Zenject;
using Cysharp.Threading.Tasks;

public class AppStartup : MonoBehaviour
{
    private ISceneLoader _sceneLoader;

    [Inject]
    public void Construct(ISceneLoader sceneLoader)
    {
        _sceneLoader = sceneLoader;
    }

    private void Start()
    {
        InitializeGame().Forget();
    }

    private async UniTask InitializeGame()
    {
        Debug.Log("[AppStartup] Game Initializing...");
        Debug.Log("[AppStartup] Loading MainMenu...");
        await _sceneLoader.LoadSceneAsync("MainMenu");
    }
}