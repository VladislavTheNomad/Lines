using System;
using UnityEngine;
using Zenject;

namespace Lines
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class BallView : MonoBehaviour
    {
        [SerializeField] private GameObject lightComponent;

        private SpriteRenderer _spriteRenderer;
        private SkinService _skinService;
        private BallColor _currentColor;

        [Inject]
        public void Construct(SkinService skinService)
        {
            _skinService = skinService;
        }

        public void UpdateColor()
        {
            _spriteRenderer.sprite = _skinService.CurrentBallSkin.GetSprite(_currentColor);
        }

        public void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void OnEnable()
        {
            lightComponent.SetActive(false);
            _skinService.OnSkinChanged += UpdateColor;
        }

        public void SetColor(BallColor color)
        {
            _spriteRenderer.sprite = _skinService.CurrentBallSkin.GetSprite(color);
            _currentColor = color;
        }

        public void SetPosition(Vector3 spawnPos)
        {
            transform.position = spawnPos;
        }

        public void SetLight(bool switcher)
        {
            // TODO: [TASK] Implement pulsing animation using UniTask).
            lightComponent.SetActive(switcher);
        }

        public void OnDisable()
        {
            _skinService.OnSkinChanged -= UpdateColor;
        }
    }
}