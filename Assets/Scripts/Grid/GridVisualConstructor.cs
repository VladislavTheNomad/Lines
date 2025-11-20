using UnityEngine;
using UnityEngine.Tilemaps;
using Zenject;

namespace Lines
{
    public class GridVisualConstructor : MonoBehaviour
    {
        [SerializeField] private Tilemap tilemap;
        [SerializeField] private TileBase emptyTile;

        private GameConfig config;

        [Inject]
        public void Construct(GameConfig config)
        {
            this.config = config;
        }

        private void Start()
        {
            GenerateGrid(config.WidthOfMap);
        }

        private void GenerateGrid(int widthAndHeight)
        {
            for (int x = 0; x < widthAndHeight; x++)
            {
                for (int y = 0; y < widthAndHeight; y++)
                {
                    Vector3Int pos = new Vector3Int(x, y, 0);
                    tilemap.SetTile(pos, emptyTile);
                }
            }
        }
    }
}
