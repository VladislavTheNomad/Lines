using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Lines
{
    public class UIView : MonoBehaviour, IInitializable, IDisposable
    {
        [SerializeField] private TextMeshProUGUI _bestScore;
        [SerializeField] private TextMeshProUGUI _currentScore;
        [SerializeField] private Image _filler;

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
            _scoreController.ScoreChanged += UpdateCurrentScore;
            Debug.Log("UIView Initialize: SaveData.GetBestScore() = " + _saveData.GetBestScore());
            _bestScore.text = _saveData.GetBestScore().ToString();
            UpdateCurrentScore(0);
        }

        public void Dispose()
        {
            _scoreController.ScoreChanged -= UpdateCurrentScore;
        }

        private void UpdateCurrentScore(int newCurrentScore)
        {
            _currentScore.text = newCurrentScore.ToString();
            var bestScore= _scoreController.GetCurrentBestScore();
            _filler.fillAmount = bestScore > 0 ? (float)newCurrentScore / bestScore : 0f ;
        }
    }
}
