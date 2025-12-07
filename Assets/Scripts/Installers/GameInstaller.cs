using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace Lines
{
    public class GameInstaller : MonoInstaller
    {
        private const int BALLS_POOL = 81;

        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private UIView uiView;
        [SerializeField] private PauseUIView pauseUI;
        //[SerializeField] private Tilemap tilemap;
        [SerializeField] private SoundService soundService;
        [SerializeField] private TileGridService tileGridService;

        private string ballsPrefab = "BallPrefab";

        public override void InstallBindings()
        {
            Container.Bind<GameConfig>().FromInstance(gameConfig).AsSingle();
            Container.BindInterfacesAndSelfTo<SoundService>().FromInstance(soundService).AsSingle();
            //Container.Bind<Tilemap>().FromInstance(tilemap).AsSingle();
            Container.BindInterfacesAndSelfTo<UIView>().FromInstance(uiView).AsSingle();
            Container.BindInterfacesAndSelfTo<PauseUIView>().FromInstance(pauseUI).AsSingle();

            Container.Bind<IAssetProvider>().To<AssetsService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<SkinService>().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<SaveData>().AsSingle();
            Container.BindInterfacesAndSelfTo<ScoreController>().AsSingle();

            Container.BindInterfacesAndSelfTo<TileGridService>().FromInstance(tileGridService).AsSingle();
            Container.BindInterfacesAndSelfTo<PlayerInputs>().AsSingle();
            Container.Bind<GridController>().AsSingle();
            Container.Bind<BallFactory>().AsSingle();
            Container.BindInterfacesAndSelfTo<GameProcessController>().AsSingle();
            Container.BindInterfacesAndSelfTo<BallVisualizer>().AsSingle();
            Container.Bind<LineChecker>().AsSingle();
            Container.BindInterfacesAndSelfTo<Pathfinder>().AsSingle();

            var assetsProvider = Container.Resolve<IAssetProvider>();
            var ballView = assetsProvider.LoadComponent<BallView>(ballsPrefab);

            Container.BindMemoryPool<BallView, MonoMemoryPool<BallView>>()
                .WithInitialSize(BALLS_POOL)
                .FromComponentInNewPrefab(ballView.gameObject)
                .UnderTransformGroup("BallsPool");
        }
    }
}
