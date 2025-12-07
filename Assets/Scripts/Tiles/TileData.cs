using UnityEngine;

namespace Lines
{
    public enum BallColor
    {
        None,
        Red,
        Green,
        Blue,
        Yellow,
        Purple,
        Cyan
    }

    public class TileData
    {
        public bool HasBall { get; private set; }
        public BallColor BallColor { get; private set; }
        public Vector2Int Position { get; private set; }
        public Vector3 WorldPosition { get; private set; }

        public TileData(int x, int y)
        {
            Position = new Vector2Int(x, y);
            HasBall = false;
            BallColor = BallColor.None;
        }

        public void SetWorldPosition(Vector3 pos) => WorldPosition = pos;

        public void SetPosition(Vector2Int pos) => Position = pos;

        public void SetBallStatus(bool status) => HasBall = status;

        public void SetColor(BallColor color) => BallColor = color;
    }
}
