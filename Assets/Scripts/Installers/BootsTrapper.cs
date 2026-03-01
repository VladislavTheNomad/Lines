using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Lines
{
    public class BootsTrapper : IInitializable
    {
        private const int BallsPoolSize = 81;
        private const string BallsPrefabAddress = "BallPrefab";
        
        private readonly IAssetProvider _assetProvider;
        private readonly BallPool _ballPool;
        
        public BootsTrapper(IAssetProvider assets, BallPool ballPool)
        {
            _assetProvider = assets;
            _ballPool = ballPool;
        }
        
        public void Initialize()
        {
            _ = InitializeAsync();
        }

        private async UniTask InitializeAsync()
        {
            var prefab = await _assetProvider.LoadObject<GameObject>(BallsPrefabAddress);
            if (prefab is null)
            {
                Debug.LogError("GameBootstrapper: failed to load BallPrefab");
                return;
            }
            
            _ballPool.Configure(prefab, BallsPoolSize);
        }
    }
}