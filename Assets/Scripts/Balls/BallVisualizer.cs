using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Lines
{
    public class BallVisualizer : IInitializable, IDisposable
    {
        private BallFactory _factory;
        private SkinService _skinService;
        private TileGridService _tileGridService;
        private Dictionary<Vector2Int, BallView> _activeBalls = new Dictionary<Vector2Int, BallView>();

        [Inject]
        public void Construct(BallFactory ballFactory, SkinService skinService, TileGridService tileGridService)
        {
            _tileGridService = tileGridService;
            _factory = ballFactory;
            _skinService = skinService; 
        }

        public void Initialize()
        {
            _skinService.OnSkinChanged += UpdateActiveBallsVisual;
        }

        private void UpdateActiveBallsVisual()
        {
            foreach (var item in _activeBalls)
            {
                item.Value.UpdateColor();
            }
        }

        public void Dispose()
        {
            _skinService.OnSkinChanged -= UpdateActiveBallsVisual;
        }

        public void PlaceBallOnGrid(Vector2Int position, BallColor color)
        {
            if (_activeBalls.ContainsKey(position)) return;

            BallView newBall = _factory.GetBallFromPool();
            var parent = _tileGridService.GetTileTransform(position);
            
            newBall.AttachToTile(parent);
            /*newBall.SetParentPosition(parent);*/
            newBall.SetColor(color);
            _activeBalls.Add(position, newBall);
        }

        public void RemoveBallFromGrid(Vector2Int position)
        {
            if (_activeBalls.TryGetValue(position, out BallView view))
            {
                _factory.RemoveBallToPool(view);
                _activeBalls.Remove(position);
            }
        }
        
        public int GetCountOfActiveBallsDictionary() => _activeBalls.Count;
    }
}