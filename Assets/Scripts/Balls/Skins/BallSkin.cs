using UnityEngine;

namespace Lines
{
    [CreateAssetMenu(fileName = "BallSkin", menuName = "Scriptable Objects/BallSkin")]
    public class BallSkin : ScriptableObject
    {
        [SerializeField] private Sprite red;
        [SerializeField] private Sprite green;
        [SerializeField] private Sprite blue;
        [SerializeField] private Sprite yellow;
        [SerializeField] private Sprite purple;
        [SerializeField] private Sprite cyan;

        public Sprite GetSprite(BallColor color)
        {
            switch (color)
            {
                case BallColor.None:
                    return null;
                case BallColor.Red:
                    return red;
                case BallColor.Green:
                    return green;
                case BallColor.Blue:
                    return blue;
                case BallColor.Yellow:
                    return yellow;
                case BallColor.Purple:
                    return purple;
                case BallColor.Cyan:
                    return cyan;
                default:
                    return null;
            }
        }
    }
}
