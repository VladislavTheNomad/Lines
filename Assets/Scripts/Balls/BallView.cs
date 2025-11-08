using UnityEngine;

namespace Lines
{
    public class BallView : MonoBehaviour
    {
        [SerializeField] private Sprite red;
        [SerializeField] private Sprite green;
        [SerializeField] private Sprite blue;
        [SerializeField] private Sprite yellow;
        [SerializeField] private Sprite purple;
        [SerializeField] private Sprite cyan;

        private SpriteRenderer spriteRenderer;

        public void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void SetVisual(BallColor color)
        {
            switch (color)
            {
                case BallColor.None:
                    break;
                case BallColor.Red:
                    spriteRenderer.sprite = red;
                    break;
                case BallColor.Green:
                    spriteRenderer.sprite = green;
                    break;
                case BallColor.Blue:
                    spriteRenderer.sprite = blue;
                    break;
                case BallColor.Yellow:
                    spriteRenderer.sprite = yellow;
                    break;
                case BallColor.Purple:
                    spriteRenderer.sprite = purple;
                    break;
                case BallColor.Cyan:
                    spriteRenderer.sprite = cyan;
                    break;
                default:
                    break;
            }
        }

        public void SetPosition(Vector3 spawnPos)
        {
            transform.position = spawnPos;
        }
    }
}
