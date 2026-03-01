using System;
using UnityEngine;
using Zenject;

namespace Lines
{
    public class SaveData : IInitializable, IDisposable
    {
        private ScoreController _scoreController;
        private GridController _gridController;
        private SkinService _skinService;

        [Inject]
        public void Construct(ScoreController scoreController, GridController gridController, SkinService skinService)
        {
            _scoreController = scoreController;
            _gridController = gridController;
            _skinService = skinService;
        }

        public void Initialize()
        {
            Debug.Log("SaveData Initialize started");
            _gridController.OnTilemapIsOverload += SaveScore;
            _scoreController.NewScoreReached += SaveScore;
            _skinService.OnSkinChanged += SaveCurrentSkin;
            SaveCurrentSkin();

        }

        private void SaveCurrentSkin()
        {
            Debug.Log("Saving skin: " + _skinService.GetSkinSetName());
            PlayerPrefs.SetString("TileSetName", _skinService.GetSkinSetName());
        }

        public string GetCurrentSkinName() => PlayerPrefs.GetString("TileSetName");

        public void Dispose()
        {
            _gridController.OnTilemapIsOverload -= SaveScore;
            _scoreController.NewScoreReached -= SaveScore;
            _skinService.OnSkinChanged -= SaveCurrentSkin;
        }

        public int GetBestScore() => PlayerPrefs.GetInt("BestScore", 0);

        private void SaveScore()
        {
            int finalScore = _scoreController.GetCurrentScore();

            int currentBestScore = PlayerPrefs.GetInt("BestScore", 0);
            
            if (currentBestScore < finalScore)
            {
                PlayerPrefs.SetInt("BestScore", finalScore);
            }
        }
    }    
}