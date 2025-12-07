using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Lines
{
    public class Pathfinder
    {
        private Queue<Vector2Int> _queue;
        private TileData[,] _tileGrid;
        private int _gridWidth;
        private int _gridHeight;
        private bool _isInitialized;
        private bool[,] _visitedTiles;
        private Vector2Int[] _directions =
            {
            new Vector2Int(0, 1),
            new Vector2Int(0, -1),
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            };

        private TileGridService _tileGridService;

        [Inject]
        public void Construct(TileGridService tileGridService)
        {
            _tileGridService = tileGridService;
        }

        public bool TryFindPath(Vector2Int startTile, Vector2Int finishTile)
        {
            if (!_isInitialized)
            {
                _tileGrid = _tileGridService.TileGrid;
                _gridWidth = _tileGrid.GetLength(0);
                _gridHeight = _tileGrid.GetLength(1);
                _isInitialized = true;
            }

            _visitedTiles = new bool[_gridWidth, _gridHeight];
            _queue = new Queue<Vector2Int>();
            _visitedTiles[startTile.x, startTile.y] = true;
            _queue.Enqueue(startTile);

            while (_queue.Count != 0)
            {
                Vector2Int nodePosition = _queue.Dequeue();

                if (nodePosition == finishTile)
                {
                    return true;
                }

                foreach (var direction in _directions)
                {
                    Vector2Int checkablePosition = nodePosition + direction;
                    
                    if (checkablePosition.x < _gridWidth &&
                        checkablePosition.x >= 0 &&
                        checkablePosition.y < _gridHeight &&
                        checkablePosition.y >= 0)
                    {

                        TileData checkableTile = _tileGrid[checkablePosition.x, checkablePosition.y];

                        if (!checkableTile.HasBall && !_visitedTiles[checkablePosition.x,checkablePosition.y])
                        {
                            _visitedTiles[checkablePosition.x, checkablePosition.y] = true;
                            _queue.Enqueue(checkableTile.Position);
                        }
                    }
                }
            }
            return false;
        }
    }
}