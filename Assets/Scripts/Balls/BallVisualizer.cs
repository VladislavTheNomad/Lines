using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace Lines
{
    public class BallVisualizer : MonoBehaviour
    {
        private BallFactory factory;
        private TileManager tileManager;

        private Dictionary<Vector2Int, BallView> activeBalls;

        [Inject]
        public void Construct(TileManager tm, BallFactory bf)
        {
            tileManager = tm;
            factory = bf;
            activeBalls = new Dictionary<Vector2Int, BallView>();
        }

        public void PlaceBallOnGrid(Vector2Int position, BallColor color)
        {
            if (activeBalls.ContainsKey(position)) return;

            Vector3 spawnPos = tileManager.GetTileWorldPosition(position);
            BallView newBall = factory.GetBallFromPool();
            newBall.SetPosition(spawnPos);
            newBall.SetVisual(color);
            activeBalls.Add(position, newBall);
        }

        public void RemoveBallFromGrid(Vector2Int position)
        {
            if (activeBalls.TryGetValue(position, out BallView view))
            {
                factory.RemoveBallToPool(view);
                activeBalls.Remove(position);
                Debug.Log(activeBalls.Count);
            }
        }
    }
}