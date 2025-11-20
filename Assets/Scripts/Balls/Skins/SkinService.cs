using ModestTree;
using System;
using System.Linq;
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
                if (_allSkinSetNames.Contains(savedSkinName))
                {
                    CurrentBallSkin = _assetProvider.LoadObject<BallSkin>(savedSkinName);
                    _currentSkinName = savedSkinName;
                    _currentIndex = _allSkinSetNames.IndexOf(savedSkinName);
                }
                
            }
            else
            {
                CurrentBallSkin = _assetProvider.LoadObject<BallSkin>(_allSkinSetNames[_currentIndex]);
                _currentSkinName = _allSkinSetNames[_currentIndex];
            }
        }

        public void ChangeSkinToNext()
        {
            if(_currentIndex + 1 < _allSkinSetNames.Length)
            {
                _currentIndex++;
            }
            else
            {
                _currentIndex = 0;
            }
            
            CurrentBallSkin = _assetProvider.LoadObject<BallSkin>(_allSkinSetNames[_currentIndex]);
            _currentSkinName = _allSkinSetNames[_currentIndex];
            OnSkinChanged?.Invoke();
        }

        public string GetSkinSetName() => _currentSkinName;
    }
}
