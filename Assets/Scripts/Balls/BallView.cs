using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Lines
{
    public class BallView : MonoBehaviour
    {
        [SerializeField] private Image _image;

        [Range(0f, 50f)]
        [SerializeField] private float _padding = 0f;

        private SkinService _skinService;
        private BallColor _currentColor = BallColor.None; // Убедись, что по умолчанию None
        private RectTransform _rectTransform;

        [Inject]
        public void Construct(SkinService skinService)
        {
            _skinService = skinService;
        }

        public void UpdateColor()
        {
            // ПРОВЕРКА 2: Если сервис скинов еще не готов
            var skin = _skinService.CurrentBallSkin;
            if (skin == null) return;

            var s = skin.GetSprite(_currentColor);
            _image.sprite = s;

            if (s == null)
            {
                return;
            }

            var tex = s.texture;
        }

        public void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            
            if (_image == null) _image = GetComponent<Image>();
        }

        public void OnEnable()
        {
            if (_skinService == null) return;

            _skinService.OnSkinChanged += UpdateColor;

            if (_skinService.CurrentBallSkin != null && _currentColor != BallColor.None)
                UpdateColor();
        }

        public void OnDisable()
        {
            if (_skinService == null) return;
            _skinService.OnSkinChanged -= UpdateColor;
        }

        public void SetColor(BallColor color)
        {
            // Если цвет не изменился, ничего не делаем (оптимизация)
            if (_currentColor == color) return;

            _currentColor = color;
            UpdateColor();
        }

        public void SetParentPosition(Transform parentTile)
        {
            transform.position = parentTile.position;
            gameObject.SetActive(true); 
            Debug.Log($"Ball Activated: {name} at parent {parentTile.name}");
        }

        public void AttachToTile(Transform tileTransform)
        {
            if (_rectTransform == null)
                _rectTransform = GetComponent<RectTransform>();

            var tileRect = tileTransform as RectTransform;
            if (tileRect == null)
            {
                Debug.LogError("tileTransform is not RectTransform");
                return;
            }

            // делаем шар ребенком тайла (UI)
            _rectTransform.SetParent(tileRect, false);

            // растягиваем внутри тайла
            _rectTransform.anchorMin = Vector2.zero;
            _rectTransform.anchorMax = Vector2.one;

            // отступ внутрь, чтобы не перекрывал рамку
            _rectTransform.offsetMin = new Vector2(_padding, _padding);
            _rectTransform.offsetMax = new Vector2(-_padding, -_padding);

            gameObject.SetActive(true);
        }
    }
}