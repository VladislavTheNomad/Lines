using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Lines
{
    public class BallVisualizer : IInitializable, IDisposable
    {
        private BallFactory _factory;
        private TileManager _tileManager;
        private PlayerInputs _playerInputs;
        private SkinService _skinService;
        private Dictionary<Vector2Int, BallView> _activeBalls = new Dictionary<Vector2Int, BallView>();

        [Inject]
        public void Construct(TileManager tileManager, BallFactory ballFactory, PlayerInputs playerInputs, SkinService skinService)
        {
            _tileManager = tileManager;
            _factory = ballFactory;
            _playerInputs = playerInputs;
            _skinService = skinService; 
        }

        public void Initialize()
        {
            _playerInputs.OnBallSelected += SetBacklighting;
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
            _playerInputs.OnBallSelected -= SetBacklighting;
            _skinService.OnSkinChanged -= UpdateActiveBallsVisual;
        }

        public void PlaceBallOnGrid(Vector2Int position, BallColor color)
        {
            if (_activeBalls.ContainsKey(position)) return;

            Vector3 spawnPos = _tileManager.GetTileWorldPosition(position);
            BallView newBall = _factory.GetBallFromPool();
            newBall.SetPosition(spawnPos);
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

        public void SetBacklighting(Vector2Int ballPosition, bool switcher)
        {
            if(_activeBalls.TryGetValue(ballPosition, out var value))
            {
                value.SetLight(switcher);
            }
        }
        
        public int GetCountOfActiveBallsDictionary() => _activeBalls.Count;
    }
}