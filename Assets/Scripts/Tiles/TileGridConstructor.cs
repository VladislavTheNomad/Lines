using UnityEngine.Tilemaps;

namespace Lines
{
    public class TileGridConstructor
    {
        public TileData[,] ConstructTileGrid(int width, int height, Tilemap tilemap)
        {
            TileData[,] tileGrid = new TileData[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    tileGrid[x, y] = new TileData(x, y);
                }
            }

            return tileGrid;
        }
    }
}
