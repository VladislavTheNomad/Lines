using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace Lines
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private UIView uiView;
        [SerializeField] private PauseUIView pauseUI;
        [SerializeField] private SoundService soundService;
        [SerializeField] private TileGridService tileGridService;
        [SerializeField] private RectTransform _ballPoolContainer;

        public override void InstallBindings()
        {
            // Scene instances
            Container.Bind<GameConfig>().FromInstance(gameConfig).AsSingle();
            Container.BindInterfacesAndSelfTo<SoundService>().FromInstance(soundService).AsSingle();
            Container.BindInterfacesAndSelfTo<UIView>().FromInstance(uiView).AsSingle();
            Container.BindInterfacesAndSelfTo<PauseUIView>().FromInstance(pauseUI).AsSingle();
            Container.BindInterfacesAndSelfTo<TileGridService>().FromInstance(tileGridService).AsSingle();

            // Services
            Container.Bind<IAssetProvider>().To<AssetsService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<SkinService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<SaveData>().AsSingle();
            Container.BindInterfacesAndSelfTo<ScoreController>().AsSingle();

            Container.Bind<RectTransform>()
                .WithId("PoolContainer")
                .FromInstance(_ballPoolContainer)
                .AsSingle();
            
            // Gameplay
            Container.BindInterfacesAndSelfTo<PlayerInputs>().AsSingle();
            Container.Bind<GridController>().AsSingle();
            Container.Bind<BallPool>().AsSingle();
            Container.Bind<BallFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameProcessController>().AsSingle();
            Container.BindInterfacesAndSelfTo<BallVisualizer>().AsSingle();
            Container.Bind<LineChecker>().AsSingle();
            Container.BindInterfacesAndSelfTo<Pathfinder>().AsSingle();

            // Bootstrapper that loads Addressables async and configures the pool
            Container.BindInterfacesTo<BootsTrapper>().AsSingle().NonLazy();
        }
    }
}
