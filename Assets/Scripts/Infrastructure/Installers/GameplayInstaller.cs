using UnityEngine;
using Zenject;
using ZombieSurvivors.Core.Input;
using ZombieSurvivors.Core.Spawn;
using ZombieSurvivors.Gameplay.Player;
using ZombieSurvivors.Gameplay.Enemies;
using ZombieSurvivors.Gameplay.Camera;
using ZombieSurvivors.UI;
using ZombieSurvivors.Gameplay.Upgrades;
using ZombieSurvivors.Infrastructure.States;
using System.Collections.Generic;
using ZombieSurvivors.Gameplay.Spawning;
using Scripts.Gameplay.Player;

namespace ZombieSurvivors.Infrastructure.Installers
{
    public class GameplayInstaller : MonoInstaller
    {
        [Header("References")]
        [SerializeField] private InputReader _inputReader;
        [SerializeField] private PlayerMovement _playerMovement;
        [SerializeField] private CameraFollower _cameraFollower;
        [SerializeField] private HUDView _hudView;
        [SerializeField] private PauseView _pauseView;
        [SerializeField] private LevelUpView _levelUpView;
        [SerializeField] private PlayerStats _playerStats;
        [SerializeField] private GameOverView _gameOverView;

        [Header("Spawn Settings")]
        [SerializeField] private SpawnerSettings _spawnerSettings;
        [SerializeField] private Transform _enemyContainer;
        [SerializeField] private List<UpgradeData> _availableUpgrades;
        [SerializeField] private WaveSettings _waveSettings;

        public override void InstallBindings()
        {
            Container.Bind<InputReader>()
                .FromScriptableObject(_inputReader)
                .AsSingle();

            Container.Bind<PlayerMovement>()
                .FromInstance(_playerMovement)
                .AsSingle();

            Container.Bind<Transform>()
                .WithId("Player")
                .FromInstance(_playerMovement.transform);

            Container.BindInstance(_spawnerSettings)
                .AsSingle();

            Container.Bind<Transform>()
                .WithId("EnemyContainer")
                .FromInstance(_enemyContainer);

            Container.BindInterfacesTo<PlayerMediator>()
                .AsSingle();

            Container.BindInterfacesTo<EnemySpawner>()
                .AsSingle();
            Container.BindInterfacesAndSelfTo<GameStateMachine>().AsSingle().NonLazy();

            Container.Bind<CameraFollower>()
                .FromInstance(_cameraFollower)
                .AsSingle();

            Container.BindInstance(_playerStats).AsSingle();
            Container.BindInstance(_hudView).AsSingle();
            Container.BindInterfacesAndSelfTo<HUDPresenter>().AsSingle().NonLazy();

            Container.BindInstance(_levelUpView).AsSingle();
            Container.BindInstance(_availableUpgrades).AsSingle();
            Container.BindInterfacesAndSelfTo<LevelUpPresenter>().AsSingle().NonLazy();

            Container.BindInstance(_waveSettings).AsSingle();
            Container.BindInterfacesTo<WaveSpawner>().AsSingle();

            Container.BindInstance(_pauseView).AsSingle();
            Container.BindInterfacesAndSelfTo<PausePresenter>().AsSingle().NonLazy();

            Container.BindInstance(_gameOverView).AsSingle();
            Container.BindInterfacesAndSelfTo<GameOverPresenter>().AsSingle().NonLazy();


            Debug.Log("[GameplayInstaller] All bindings completed successfully.");
        }
    }
}