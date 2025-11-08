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
        public bool hasBall { get; set; }
        public BallColor ballColor { get; set; }
        public Vector2Int position { get; private set; }
        public Vector3 WorldPosition { get; private set; }

        public TileData(int x, int y)
        {
            position = new Vector2Int(x, y);
            hasBall = false;
            ballColor = BallColor.None;
        }
    }
}
