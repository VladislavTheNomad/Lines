using UnityEngine;

namespace Lines
{
    public class BackGroundFitter : MonoBehaviour
    {
        void Start()
        {
            var sr = GetComponent<SpriteRenderer>();
            if (!sr) return;

            float worldHeight = Camera.main.orthographicSize * 2f;
            float worldWidth = worldHeight * Screen.width / Screen.height;

            transform.localScale = new Vector3(
                worldWidth / sr.sprite.bounds.size.x,
                worldHeight / sr.sprite.bounds.size.y,
                1
            );
        }

    }
}
