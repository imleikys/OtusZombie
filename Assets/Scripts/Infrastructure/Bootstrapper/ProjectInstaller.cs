using Zenject;
using UnityEngine;
using ZombieSurvivors.Infrastructure.SaveLoad;

public class ProjectInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<SceneLoaderService>().AsSingle();
        Container.Bind<SaveService>().AsSingle().NonLazy();
        
        Debug.Log("[ProjectInstaller] Global services bound.");
    }
}