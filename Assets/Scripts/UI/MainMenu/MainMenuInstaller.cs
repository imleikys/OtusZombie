using UnityEngine;
using Zenject;

public class MainMenuInstaller : MonoInstaller
{
    [SerializeField] private MainMenuView _view;

    public override void InstallBindings()
    {
        Container.Bind<MainMenuView>().FromInstance(_view).AsSingle();
        Container.BindInterfacesAndSelfTo<MainMenuPresenter>().AsSingle().NonLazy();
    }
}