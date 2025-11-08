using System;
using Zenject;

namespace Lines
{
    public class GameProcessController : IDisposable
    {
        private GridController gridController;
        private TileManager tileManager;
        private GameConfig gameConfig;
        private MouseClickHandler mouseClickHandler;

        [Inject]
        public void Construct(GridController gridController, GameConfig gameConfig, TileManager tileManager, MouseClickHandler mouseClickHandler)
        {
            this.gridController = gridController;
            this.tileManager = tileManager;
            this.gameConfig = gameConfig;
            this.mouseClickHandler = mouseClickHandler;

            gridController.PlayerMoveEnds += ComputerTurn;

            GameInitialization();
        }

        public void Dispose()
        {
            gridController.PlayerMoveEnds -= ComputerTurn;
        }

        private void ComputerTurn()
        {
            mouseClickHandler.EndPlayerTurn();
            gridController.AddNewBallsOnMap(gameConfig.NumberOfBallsPerTurn);
            mouseClickHandler.GetTurnToPlayer();
        }

        private void GameInitialization()
        {
            tileManager.ConstructGameMap();
            gridController.AddNewBallsOnMap(gameConfig.InitialNumberOfBalls);
            mouseClickHandler.GetTurnToPlayer();
        }
    
    }
}
