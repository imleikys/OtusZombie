using Cysharp.Threading.Tasks; // UniTask
using UnityEngine.SceneManagement;

public interface ISceneLoader
{
    UniTask LoadSceneAsync(string sceneName);
}

public class SceneLoaderService : ISceneLoader
{
    public async UniTask LoadSceneAsync(string sceneName)
    {
        await SceneManager.LoadSceneAsync(sceneName).ToUniTask();
    }
}