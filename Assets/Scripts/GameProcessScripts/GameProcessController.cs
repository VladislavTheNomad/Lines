using System;
using System.Threading.Tasks;
using Zenject;

namespace Lines
{
    public class GameProcessController : IDisposable, IInitializable
    {
        public event Action OnGameOver;

        private GridController _gridController;
        private TileManager _tileManager;
        private GameConfig _gameConfig;
        private PlayerInputs _playerInputs;
        private LineChecker _lineChecker;

        [Inject]
        public void Construct(GridController gridController, GameConfig gameConfig, TileManager tileManager, PlayerInputs playerInputs, LineChecker lineChecker)
        {
            _gridController = gridController;
            _tileManager = tileManager;
            _gameConfig = gameConfig;
            _playerInputs = playerInputs;
            _lineChecker = lineChecker;

            gridController.OnPlayerMoveEnds += ComputerTurn;
            gridController.OnTilemapIsOverload += StartGameOver;
        }

        public void Initialize()
        {
            GameInitialization();
        }

        public void Dispose()
        {
            _gridController.OnPlayerMoveEnds -= ComputerTurn;
            _gridController.OnTilemapIsOverload -= StartGameOver;
        }

        public void GameInitialization()
        {
            _tileManager.ConstructGameMap();
            _gridController.RemoveAllMap();

            _gridController.AddNewBallsOnMap(_gameConfig.InitialNumberOfBalls);
            _playerInputs.GetTurnToPlayer();
        }

        private void ComputerTurn()
        {
            _playerInputs.EndPlayerTurn();

            bool lineComplete = _lineChecker.CheckAllLines(BringingPoints.Yes);

            if (!lineComplete)
            {
                _gridController.AddNewBallsOnMap(_gameConfig.NumberOfBallsPerTurn);
                _lineChecker.CheckAllLines(BringingPoints.No);
            }

            _playerInputs.GetTurnToPlayer();
        }

        private void StartGameOver()
        {
            _playerInputs.Dispose();
            OnGameOver?.Invoke();
        }
    }
}
