using System;
using System.Threading.Tasks;
using Zenject;

namespace Lines
{
    public class GameProcessController : IDisposable, IInitializable
    {
        public event Action OnGameOver;

        private GridController _gridController;
        private GameConfig _gameConfig;
        private PlayerInputs _playerInputs;
        private LineChecker _lineChecker;
        private TileGridService _tileGridService;

        [Inject]
        public void Construct(GridController gridController, GameConfig gameConfig, PlayerInputs playerInputs, LineChecker lineChecker, TileGridService tileGridService)
        {
            _gridController = gridController;
            _gameConfig = gameConfig;
            _playerInputs = playerInputs;
            _lineChecker = lineChecker;
            _tileGridService = tileGridService;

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
            _tileGridService.ConstructGameMap();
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
