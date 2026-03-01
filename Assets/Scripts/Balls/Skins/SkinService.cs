using ModestTree;
using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;

namespace Lines
{
    public class SkinService : IInitializable
    {
        public event Action OnSkinChanged;

        private IAssetProvider _assetProvider;
        private GameConfig _gameConfig;
        private SaveData _saveData;
        
        private string[] _allSkinSetNames;
        private int _currentIndex = 0;
        private string _currentSkinName;
        private int _loadVersion = 0;

        public BallSkin CurrentBallSkin { get; private set; }

        [Inject]
        public void Construct(IAssetProvider assetProvider, GameConfig gameConfig, SaveData saveData)
        {
            _assetProvider = assetProvider;
            _gameConfig = gameConfig;
            _saveData = saveData;
        }

        public void Initialize()
        {
            _allSkinSetNames = _gameConfig.SetNames;

            string savedSkinName = _saveData.GetCurrentSkinName();
            if (!string.IsNullOrEmpty(savedSkinName))
            {
                if (!_allSkinSetNames.Contains(savedSkinName)) return;
                
                _currentSkinName = savedSkinName;
                _currentIndex = _allSkinSetNames.IndexOf(savedSkinName);

            }
            else
            {
                _currentIndex = 0;
                _currentSkinName = _allSkinSetNames[_currentIndex];
            }
            
            _ = LoadCurrentSkinAsync();
        }

        public void ChangeSkinToNext()
        {
            if (_allSkinSetNames == null || _allSkinSetNames.Length == 0)
                return;

            _currentIndex = (_currentIndex + 1) % _allSkinSetNames.Length;
            _currentSkinName = _allSkinSetNames[_currentIndex];

            _ = LoadCurrentSkinAsync();
        }

        private UniTask LoadCurrentSkinAsync()
        {
            return LoadCurrentSkinAsyncImpl();

            async UniTask LoadCurrentSkinAsyncImpl()
            {
                var myVersion = ++_loadVersion;
                var skinName = _currentSkinName;

                var skin = await _assetProvider.LoadObject<BallSkin>(skinName);

                if (myVersion != _loadVersion)
                    return;

                if (skin == null)
                {
                    Debug.LogError($"SkinService: failed to load skin '{skinName}'");
                    return;
                }

                CurrentBallSkin = skin;
                OnSkinChanged?.Invoke();
            }
        }

        public string GetSkinSetName() => _currentSkinName;
        
        
    }
}
