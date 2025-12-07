//using UnityEngine;
//using UnityEngine.Tilemaps;
//using Zenject;

//namespace Lines
//{
//    public class TileManager
//    {
//        private TileGridService _tileGridService;
//        private GameConfig _gameConfig;

//        public TileData[,] TileGrid { get; private set; }

//        [Inject]
//        public void Construct(TileGridService tileGridService, GameConfig gameConfig)
//        {

//            _gameConfig = gameConfig;
//            _tileGridService = tileGridService;
//        }

//        public void ConstructGameMap()
//        {
//            TileGrid = _tileGridService.ConstructTileGrid(_gameConfig.WidthOfMap, _gameConfig.HeightOfMap);
//            _tileGridService.GenerateVisualGrid(_gameConfig.WidthOfMap);
//        }
//    }
//}
