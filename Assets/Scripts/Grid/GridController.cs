using System;
using System.Linq;
using UnityEngine;
using Zenject;

namespace Lines
{
    public class GridController
    {
        public event Action PlayerMoveEnds;

        private TileManager tileManager;
        private BallVisualizer ballVisualizer;
        private GameConfig gameConfig;

        [Inject]
        public void Construct(TileManager tileManager, BallVisualizer ballVisualizer, GameConfig gameConfig)
        {
            this.tileManager = tileManager;
            this.ballVisualizer = ballVisualizer;
            this.gameConfig = gameConfig;
        }

        public void AddNewBallsOnMap(int numberOfBalls)
        {
            int height = gameConfig.HeightOfMap;
            int width = gameConfig.WidthOfMap;

            for (int i = 0; i < numberOfBalls; i++)
            {
                int rndHeight = UnityEngine.Random.Range(0, height);
                int rndWidth = UnityEngine.Random.Range(0, width);

                TileData chosenTile = tileManager.TileGrid[rndWidth, rndHeight];

                if (chosenTile.hasBall)
                {
                    i--;
                    continue;
                }

                var possibleColors = Enum.GetValues(typeof(BallColor)).Cast<BallColor>().Where(x => x != BallColor.None).ToArray();
                int rndIndex = UnityEngine.Random.Range(0, possibleColors.Length);
                BallColor chosenColor = possibleColors[rndIndex];

                tileManager.TileGrid[rndWidth, rndHeight].hasBall = true;
                tileManager.TileGrid[rndWidth, rndHeight].ballColor = chosenColor;

                Vector2Int chosenTilePos = chosenTile.position;
                ballVisualizer.PlaceBallOnGrid(chosenTilePos, chosenColor);
            }
        }

        public void MoveBall(Vector2Int departurePoint, Vector2Int destinationPoint)
        {
            TileData destinationTile = tileManager.TileGrid[destinationPoint.x, destinationPoint.y];
            TileData departureTile = tileManager.TileGrid[departurePoint.x, departurePoint.y];

            AddBallData(destinationTile, departureTile.ballColor);
            RemoveBallData(departureTile);

            PlayerMoveEnds?.Invoke();
        }

        private void AddBallData(TileData tile, BallColor color)
        {
            tile.hasBall = true;
            tile.ballColor = color;
            ballVisualizer.PlaceBallOnGrid(tile.position, color);
        }

        private void RemoveBallData(TileData tile)
        {
            tile.hasBall = false;
            tile.ballColor = BallColor.None;
            ballVisualizer.RemoveBallFromGrid(tile.position);
        }
    }
}