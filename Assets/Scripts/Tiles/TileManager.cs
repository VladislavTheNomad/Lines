using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace Lines
{
    public class TileManager
    {
        private TileGridConstructor tileGridConstructor;
        private Tilemap tilemap;
        private GameConfig gameConfig;

        public TileData[,] TileGrid { get; private set; }

        [Inject]
        public void Construct(TileGridConstructor tileGridConstructor, Tilemap tilemap, GameConfig gameConfig)
        {
            this.tileGridConstructor = tileGridConstructor;
            this.tilemap = tilemap;
            this.gameConfig = gameConfig;
        }

        public void ConstructGameMap()
        {
            TileGrid = tileGridConstructor.ConstructTileGrid(gameConfig.WidthOfMap, gameConfig.HeightOfMap, tilemap);
        }

        public TileData GetTileDataAt(Vector3 worldPos)
        {
            Vector3Int cellPos = tilemap.WorldToCell(worldPos);

            if (
                cellPos.x < 0 || cellPos.x >= gameConfig.WidthOfMap ||
                cellPos.y < 0 || cellPos.y >= gameConfig.HeightOfMap
               )
            {
                return null;
            }

            return TileGrid[cellPos.x, cellPos.y];
        }

        public Vector3 GetTileWorldPosition(Vector2Int tilePos)
        {
            Vector3Int pos = new Vector3Int(tilePos.x, tilePos.y, 0);
            Vector3 worldPos = tilemap.GetCellCenterWorld(pos);
            return worldPos;
        }
    }
}
