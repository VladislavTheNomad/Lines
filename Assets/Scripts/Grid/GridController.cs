using System;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Lines
{
    public class GridController
    {
        public event Action OnPlayerMoveEnds;
        public event Action OnTilemapIsOverload;

        private TileManager _tileManager;
        private BallVisualizer _ballVisualizer;

        private int _height;
        private int _width;

        [Inject]
        public void Construct(TileManager tileManager, BallVisualizer ballVisualizer, GameConfig gameConfig)
        {
            _tileManager = tileManager;
            _ballVisualizer = ballVisualizer;

            _height = gameConfig.HeightOfMap;
            _width = gameConfig.WidthOfMap;
        }

        public void AddNewBallsOnMap(int numberOfBalls)
        {
            if (CheckOverloading(numberOfBalls))
            {
                OnTilemapIsOverload?.Invoke();
                return;
            }

            var emptyTiles = _tileManager.TileGrid.Cast<TileData>().Where(x => !x.HasBall).ToList();
            var possibleColors = Enum.GetValues(typeof(BallColor)).Cast<BallColor>().Where(x => x != BallColor.None).ToArray();

            for (int i = 0; i < numberOfBalls; i++)
            {
                int rnd = UnityEngine.Random.Range(0, emptyTiles.Count);

                TileData chosenTile = emptyTiles[rnd];
                emptyTiles.RemoveAt(rnd);

                int rndIndex = UnityEngine.Random.Range(0, possibleColors.Length);
                BallColor chosenColor = possibleColors[rndIndex];

                chosenTile.SetBallStatus(true);
                chosenTile.SetColor(chosenColor);

                Vector2Int chosenTilePos = chosenTile.Position;
                _ballVisualizer.PlaceBallOnGrid(chosenTilePos, chosenColor);
            }
        }

        public void MoveBall(Vector2Int departurePoint, Vector2Int destinationPoint)
        {
            TileData destinationTile = _tileManager.TileGrid[destinationPoint.x, destinationPoint.y];
            TileData departureTile = _tileManager.TileGrid[departurePoint.x, departurePoint.y];

            AddBallData(destinationTile, departureTile.BallColor);
            RemoveBallData(departureTile);

            OnPlayerMoveEnds?.Invoke();
        }

        public void RemoveBallData(TileData tile)
        {
            tile.SetBallStatus(false);
            tile.SetColor(BallColor.None);
            _ballVisualizer.RemoveBallFromGrid(tile.Position);
        }

        public void RemoveAllMap()
        {
            foreach (var item in _tileManager.TileGrid.Cast<TileData>())
            {
                RemoveBallData(item);
            }
        }

        private void AddBallData(TileData tile, BallColor color)
        {
            tile.SetBallStatus(true);
            tile.SetColor(color);
            _ballVisualizer.PlaceBallOnGrid(tile.Position, color);
        }

        private bool CheckOverloading(int newBalls)
        {
            if (_ballVisualizer.GetCountOfActiveBallsDictionary() + newBalls >= _tileManager.TileGrid.Length)
            {
                return true;
            }

            return false;
        }
    }
}