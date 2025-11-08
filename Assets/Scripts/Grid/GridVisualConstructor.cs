using UnityEngine;
using UnityEngine.Tilemaps;

namespace Lines
{
    public class GridVisualConstructor : MonoBehaviour
    {
        [SerializeField] private Tilemap tilemap;
        [SerializeField] private TileBase emptyTile;
        [SerializeField] private int gridSize = 9;

        private void Start()
        {
            GenerateGrid();
        }

        private void GenerateGrid()
        {
            for (int x = 0; x < gridSize; x++)
            {
                for (int y = 0; y < gridSize; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);
                    tilemap.SetTile(pos, emptyTile);
                }
            }
        }
    }
}
