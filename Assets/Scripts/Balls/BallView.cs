using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Lines
{
    public class BallView : MonoBehaviour
    {
        [SerializeField] private Image _image;

        [Range(0f, 50f)]
        [SerializeField] private float _padding = 10f;

        private SkinService _skinService;
        private BallColor _currentColor;
        private RectTransform _rectTransform;

        [Inject]
        public void Construct(SkinService skinService)
        {
            _skinService = skinService;
        }

        public void UpdateColor()
        {
            _image.sprite = _skinService.CurrentBallSkin.GetSprite(_currentColor);
        }

        public void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void OnEnable()
        {
            _skinService.OnSkinChanged += UpdateColor;
        }

        public void SetParent(Transform parentTile)
        {
            transform.SetParent(parentTile, false);

            transform.localPosition = Vector3.zero;

            _rectTransform.anchorMin = Vector2.zero;
            _rectTransform.anchorMax = Vector2.one;

            _rectTransform.offsetMin = new Vector2(_padding, _padding);
            _rectTransform.offsetMax = new Vector2(-_padding, -_padding);

            _rectTransform.localScale = Vector3.one;
            //gameObject.SetActive(true);
        }

        public void SetColor(BallColor color)
        {
            _image.sprite = _skinService.CurrentBallSkin.GetSprite(color);
            _currentColor = color;
        }

        public void OnDisable()
        {
            _skinService.OnSkinChanged -= UpdateColor;
        }
    }
}