using System;
using Zenject;

namespace Lines
{
    public class ScoreController : IInitializable
    {
        public event Action<int> ScoreChanged;
        public event Action NewScoreReached;

        private int _currentScore = 0;
        private int _currentBestScore = 0;
        private SaveData _saveData;
        private GameConfig _gameConfig;

        [Inject]
        public void Construct(SaveData saveData, GameConfig gameConfig)
        {
            _saveData = saveData;
            _gameConfig = gameConfig;
        }

       
        public void Initialize()
        {
            _currentBestScore = _saveData.GetBestScore();
        }

        public int GetCurrentScore() => _currentScore;
        
        public int GetCurrentBestScore() => _currentBestScore;

        public void MathFromScoreTable(TypeOfLine typeOfLine, int ballsInRow)
        {
            int scoreToAdd;

            switch (typeOfLine)
            {
                case TypeOfLine.Straight:
                    scoreToAdd = _gameConfig.InitialScoreForStraightLine + (ballsInRow - _gameConfig.MinimumBallsInLine) * _gameConfig.ScoreForAdditionalBallInStraightLine;
                    break;
                case TypeOfLine.Diagonal:
                    scoreToAdd = _gameConfig.InitialScoreForDiagonalLine + (ballsInRow - _gameConfig.MinimumBallsInLine) * _gameConfig.ScoreForAdditionalBallInStraightLine;
                    break;
                default:
                    scoreToAdd = 0;
                    break;
            }

            AddScore(scoreToAdd);
        }

        private void AddScore(int num)
        {
            _currentScore += num;
            ScoreChanged?.Invoke(_currentScore);
            CheckNewRecord();
        }

        private void CheckNewRecord()
        {
            if (_currentBestScore < _currentScore)
            {
                NewScoreReached?.Invoke();
                _currentBestScore = _currentScore;
            }
        }
    }
}
