using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Zenject;

namespace Lines
{
    [RequireComponent(typeof(Image))]
    public class TileUI : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private Sprite _tileBasic;
        [SerializeField] private Sprite _tileActivated;

        private TileData _tileData;
        private UnityAction _activeListener;
        private Image _image;
        private UnityAction _activatorListener;
        private TileGridService _tileGridService;

        [Inject]
        public void Construct(TileGridService tileGridService)
        {
            _tileGridService = tileGridService;
        }

        public void Awake()
        {
            _image = GetComponent<Image>();
        }

        public void SetTileData(TileData tileData)
        {
            _tileData = tileData;
        }
        
        public Transform GetTransform() => this.transform;

        public void SetupListener(PlayerInputs playerInputs)
        {
            _activatorListener = () => ActivateTileSelection(true);
            _button.onClick.AddListener(_activatorListener);

            _activeListener = () => playerInputs.ActionsOnClick(_tileData);
            _button.onClick.AddListener(_activeListener);
        }

        public void ActivateTileSelection(bool isActivate)
        {
            if (isActivate && _tileData.HasBall)
            {
                _image.sprite = _tileActivated;
                _tileGridService.ChangeSelectedTile(_tileData.Position);
            }
            else if (!isActivate)
            {
                _image.sprite = _tileBasic;
            }
        }

        public void OnDestroy()
        {
            _button.onClick.RemoveAllListeners();
        }
    }
}
