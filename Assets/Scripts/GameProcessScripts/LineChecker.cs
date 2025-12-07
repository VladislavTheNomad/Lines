using System;
using System.Collections.Generic;
using Zenject;

namespace Lines
{
    public enum CheckDiagonalLineMode
    {
        Normal,
        Reverse,
    }

    public enum BringingPoints
    {
        Yes,
        No,
    }

    public enum TypeOfLine
    {
        Straight,
        Diagonal,
    }

    public class LineChecker
    {
        public event Action OnLinesDeleted; 

        private GameConfig _gameConfig;
        private GridController _gridController;
        private ScoreController _scoreController;
        private TileGridService _tileGridService;
        private TileData[,] _tileGrid;
        private BallColor _checkColor;
        private List<TileData> _potentialLine;
        private List<TileData> _tilesToDelete;
        private BringingPoints _mode;
        private int _minimumBallsInLine;
        private bool _isLineCompleted;

        [Inject]
        public void Construct(GameConfig gameConfig, GridController gridController, ScoreController scoreController, TileGridService tileGridService)
        {
            _gameConfig = gameConfig;
            _gridController = gridController;
            _scoreController = scoreController;
            _tileGridService = tileGridService;

            _minimumBallsInLine = gameConfig.MinimumBallsInLine;
        }

        public bool CheckAllLines(BringingPoints mode)
        {
            _isLineCompleted = false;
            _mode = mode;
            _tileGrid = _tileGridService.TileGrid;
            _tilesToDelete = new List<TileData>();

            VerticalLines();

            HorizontalLines();

            DiagonalLeftMapFace();

            DiagonalBottomMapFace();

            DiagonalRightMapFace();

            DiagonalBottomMapFaceReversed();

            ClearLines();

            return _isLineCompleted;
        }

        private void HorizontalLines()
        {
            for (int y = 0; y < _gameConfig.HeightOfMap; y++)
            {
                _potentialLine = new List<TileData>();

                for (int x = 0; x < _gameConfig.WidthOfMap; x++)
                {
                    CheckConditions(x, y, TypeOfLine.Straight);
                }

                CheckLineComplection(TypeOfLine.Straight);
            }
        }

        private void VerticalLines()
        {
            for (int x = 0; x < _gameConfig.WidthOfMap; x++)
            {
                _potentialLine = new List<TileData>();

                for (int y = 0; y < _gameConfig.HeightOfMap; y++)
                {
                    CheckConditions(x, y, TypeOfLine.Straight);
                }

                CheckLineComplection(TypeOfLine.Straight);
            }
        }

        private void DiagonalBottomMapFaceReversed()
        {
            int y = 0;

            for (int x = _gameConfig.WidthOfMap-1; x > 0; x--)
            {
                _potentialLine = new List<TileData>();
                CheckDiagonal(x, y, CheckDiagonalLineMode.Reverse);
                CheckLineComplection(TypeOfLine.Diagonal);
            }
        }

        private void DiagonalRightMapFace()
        {
            int x = _gameConfig.WidthOfMap-1;

            for (int y = _gameConfig.HeightOfMap-1; y >= 0; y--)
            {
                _potentialLine = new List<TileData>();
                CheckDiagonal(x, y, CheckDiagonalLineMode.Reverse);
                CheckLineComplection(TypeOfLine.Diagonal);
            }
        }

        private void DiagonalLeftMapFace()
        {
            int x = 0;

            for (int y = _gameConfig.HeightOfMap-1; y >= 0; y--)
            {
                _potentialLine = new List<TileData>();
                CheckDiagonal(x, y, CheckDiagonalLineMode.Normal);
                CheckLineComplection(TypeOfLine.Diagonal);
            }
        }

        private void DiagonalBottomMapFace()
        {
            int y = 0;

            for (int x = 0; x < _gameConfig.WidthOfMap; x++)
            {
                _potentialLine = new List<TileData>();
                CheckDiagonal(x, y, CheckDiagonalLineMode.Normal);
                CheckLineComplection(TypeOfLine.Diagonal);
            }
        }

        private void CheckDiagonal(int x, int y, CheckDiagonalLineMode mode)
        {
            while (x < _gameConfig.WidthOfMap && y < _gameConfig.HeightOfMap && x >= 0 && y >= 0)
            {
                CheckConditions(x, y, TypeOfLine.Diagonal);

                switch (mode)
                {
                    case CheckDiagonalLineMode.Normal:
                        x++;
                        y++;
                        break;

                    case CheckDiagonalLineMode.Reverse:
                        x--;
                        y++;
                        break;

                    default:
                        break;
                }
            }
        }

        private void ClearLines()
        {
            if(_tilesToDelete.Count > 0)
            {
                OnLinesDeleted?.Invoke();
            }

            foreach (var tile in _tilesToDelete)
            {
                _gridController.RemoveBallData(tile);
            }
        }

        private void CheckConditions(int x, int y, TypeOfLine typeOfLine)
        {
            if (_tileGrid[x, y].HasBall && _potentialLine.Count == 0)
            {
                StartFormTheLine(x, y);
            }

            else if (_tileGrid[x, y].HasBall && _potentialLine.Count > 0)
            {
                if (_tileGrid[x, y].BallColor == _checkColor)
                {
                    AddNewBallInRow(x, y);
                }
                else
                {
                    CheckLineComplection(typeOfLine);
                    StartFormTheLine(x, y);
                }
            }

            else if (!_tileGrid[x, y].HasBall)
            {
                CheckLineComplection(typeOfLine);
            }
        }

        private void CheckLineComplection(TypeOfLine typeOfLine)
        {
            if (_potentialLine.Count >= _minimumBallsInLine)
            {
                if (_mode == BringingPoints.Yes)
                {
                    _isLineCompleted = true;
                    _scoreController.MathFromScoreTable(typeOfLine, _potentialLine.Count);
                }

                foreach (var tile in _potentialLine)
                {
                    _tilesToDelete.Add(tile);
                }
            }
            _potentialLine.Clear();
        }

        private void AddNewBallInRow(int x, int y)
        {
            _potentialLine.Add(_tileGrid[x, y]);
        }

        private void StartFormTheLine(int x, int y)
        {
            _potentialLine = new List<TileData>();
            _potentialLine.Add(_tileGrid[x, y]);
            _checkColor = _tileGrid[x, y].BallColor;
        }
    }
}
