using System;
using TMPro;
using UnityEngine;
using Zenject;

namespace Lines
{
    public class UIView : MonoBehaviour, IInitializable, IDisposable
    {
        [SerializeField] private TextMeshProUGUI _bestScore;
        [SerializeField] private TextMeshProUGUI _currentScore;

        private ScoreController _scoreController;
        private SaveData _saveData;

        [Inject]
        public void Construct(ScoreController scoreController, SaveData saveData)
        {
            _scoreController = scoreController;
            _saveData = saveData;
        }

        public void Initialize()
        {
            _scoreController.ScoreChanged += UpdateCurrentscore;
            Debug.Log("UIView Initialize: SaveData.GetBestScore() = " + _saveData.GetBestScore());
            _bestScore.text = _saveData.GetBestScore().ToString();
            UpdateCurrentscore(0);
        }

        public void Dispose()
        {
            _scoreController.ScoreChanged -= UpdateCurrentscore;
        }

        private void UpdateCurrentscore(int newCurrentScore)
        {
            _currentScore.text = newCurrentScore.ToString();
        }
    }
}
