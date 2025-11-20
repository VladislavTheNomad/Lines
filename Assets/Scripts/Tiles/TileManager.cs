using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace Lines
{
    public class TileManager
    {
        private TileGridConstructor _tileGridConstructor;
        private Tilemap _tilemap;
        private GameConfig _gameConfig;

        public TileData[,] TileGrid { get; private set; }

        [Inject]
        public void Construct(TileGridConstructor tileGridConstructor, Tilemap tilemap, GameConfig gameConfig)
        {
            _tileGridConstructor = tileGridConstructor;
            _tilemap = tilemap;
            _gameConfig = gameConfig;
        }

        public void ConstructGameMap()
        {
            TileGrid = _tileGridConstructor.ConstructTileGrid(_gameConfig.WidthOfMap, _gameConfig.HeightOfMap);
        }

        public TileData GetTileDataAt(Vector3 worldPos)
        {
            Vector3Int cellPos = _tilemap.WorldToCell(worldPos);

            if (
                cellPos.x < 0 || cellPos.x >= _gameConfig.WidthOfMap ||
                cellPos.y < 0 || cellPos.y >= _gameConfig.HeightOfMap
               )
            {
                return null;
            }

            return TileGrid[cellPos.x, cellPos.y];
        }

        public Vector3 GetTileWorldPosition(Vector2Int tilePos)
        {
            Vector3Int pos = new Vector3Int(tilePos.x, tilePos.y, 0);
            Vector3 worldPos = _tilemap.GetCellCenterWorld(pos);
            return worldPos;
        }
    }
}
