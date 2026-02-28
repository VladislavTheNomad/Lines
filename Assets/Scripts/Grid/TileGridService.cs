using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Lines
{
    public class TileGridService : MonoBehaviour, IInitializable
    {
        [SerializeField] private GameObject _tilePrefab;
        [SerializeField] private RectTransform _gridContainer;

        private PlayerInputs _playerInputs;
        private CanvasGroup _canvasGroup;
        private DiContainer _container;
        private GameConfig _gameConfig;
        private Dictionary<Vector2Int, TileUI> _tiles = new Dictionary<Vector2Int, TileUI>();
        private Vector2Int _selectedTilePosition;

        public TileData[,] TileGrid { get; private set; }

        [Inject]
        public void Construct(PlayerInputs playerInputs, DiContainer diContainer, GameConfig gameConfig)
        {
            _playerInputs = playerInputs;
            _container = diContainer;
            _gameConfig = gameConfig;
        }

        public void Initialize()
        {
            _canvasGroup = _gridContainer.GetComponent<CanvasGroup>();
        }

        public TileData[,] ConstructTileGrid(int width, int height)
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

        public void GenerateVisualGrid(int widthAndHeight)
        {
            for (int x = 0; x < widthAndHeight; x++)
            {
                for (int y = 0; y < widthAndHeight; y++)
                {
                    GameObject gameObject = _container.InstantiatePrefab(_tilePrefab, _gridContainer);
                    TileUI component = gameObject.GetComponent<TileUI>();

                    var data = TileGrid[x, y];

                    component.SetTileData(data);
                    component.SetupListener(_playerInputs);
                    _tiles.Add(data.Position, component);
                }
            }
        }

        public void ConstructGameMap()
        {
            TileGrid = ConstructTileGrid(_gameConfig.WidthOfMap, _gameConfig.HeightOfMap);
            GenerateVisualGrid(_gameConfig.WidthOfMap);
        }

        public Transform GetTileTransform(Vector2Int position)
        {
            if (_tiles.TryGetValue(position, out TileUI foundedTile))
            {
                return foundedTile.GetTransform();
            }
            
            return null;
        }

        public void SetGridActive(bool swither) => _canvasGroup.blocksRaycasts = swither;

        public void ChangeSelectedTile(Vector2Int position)
        {
            if (_selectedTilePosition == null)
            {
                _selectedTilePosition = position;
            }
            else
            {
                _tiles[_selectedTilePosition].ActivateTileSelection(false);
                _selectedTilePosition = position;
            }
        }

        internal void OffSelectedTile()
        {
            _tiles[_selectedTilePosition].ActivateTileSelection(false);
        }
    }
}
