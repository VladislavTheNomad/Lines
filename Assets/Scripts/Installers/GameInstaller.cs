using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace Lines
{
    public class GameInstaller : MonoInstaller
    {
        private const int BALLS_POOL = 81;

        [SerializeField] private GameConfig gameConfig;
        [SerializeField] private BallView ballView;
        [SerializeField] private Tilemap tilemap;
        [SerializeField] private BallVisualizer ballVisualizer;

        public override void InstallBindings()
        {
            Container.Bind<GameConfig>().FromInstance(gameConfig).AsSingle();

            Container.BindMemoryPool<BallView, MonoMemoryPool<BallView>>().
                WithInitialSize(BALLS_POOL).
                FromComponentInNewPrefab(ballView).
                UnderTransformGroup("BallsPool");

            Container.Bind<TileGridConstructor>().AsSingle().NonLazy();
            Container.Bind<MouseClickHandler>().AsSingle().NonLazy();
            Container.Bind<GridController>().AsSingle().NonLazy();
            Container.Bind<BallFactory>().AsSingle().NonLazy();
            Container.Bind<TileManager>().AsSingle().NonLazy();
            Container.Bind<GameProcessController>().AsSingle().NonLazy();

            Container.Bind<BallVisualizer>().FromInstance(ballVisualizer).AsSingle();
            Container.Bind<Tilemap>().FromInstance(tilemap).AsSingle();
        }
    }
}
