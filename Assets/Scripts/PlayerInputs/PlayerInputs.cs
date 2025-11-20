using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Zenject;

namespace Lines
{
    public class PlayerInputs : IDisposable
    {
        public event Action OnBallMoved;
        public event Action<Vector2Int, bool> OnBallSelected;

        private PlayerInputSystem _inputActions;
        private TileManager _tileManager;
        private GridController _gridController;
        private TileData _currentSelectedTile;
        private Pathfinder _pathfinder;
        private PauseUIView _pauseUI;
        private Camera _mainCamera;

        [Inject]
        public void Construct(TileManager tileManager, GridController gridController, Pathfinder pathfinder, PauseUIView pauseUI)
        {
            _tileManager = tileManager;
            _gridController = gridController;
            _pathfinder = pathfinder;
            _pauseUI = pauseUI;
            _mainCamera = Camera.main;

            _inputActions = new PlayerInputSystem();

            _inputActions.Player.MouseClick.performed += MouseClicked;
            _inputActions.Player.ExitButton.performed += PauseButtonClicked;
        }        

        public void Dispose()
        {
            _inputActions.Player.MouseClick.performed -= MouseClicked;
            _inputActions.Player.ExitButton.performed -= PauseButtonClicked;
            _inputActions.Disable();
        }

        public void GetTurnToPlayer()
        {
            _inputActions.Player.Enable();
        }

        public void EndPlayerTurn()
        {
            _inputActions.Player.Disable();
        }

        private void PauseButtonClicked(InputAction.CallbackContext context)
        {
            if (!_pauseUI.IsMenuActive())
            {
                _inputActions.Player.MouseClick.Disable();
                _pauseUI.ShowMenu();
            }
            else
            {
                _inputActions.Player.MouseClick.Enable();
                _pauseUI.CloseMenu();
            }
        }

        private void MouseClicked(InputAction.CallbackContext context)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector3 worldPos = _mainCamera.ScreenToWorldPoint(mousePos);
            worldPos.z = 0f;

            TileData clickedTile = _tileManager.GetTileDataAt(worldPos);
            if(clickedTile != null)
            {
                ActionsOnClick(clickedTile);
            }
        }

        private void ActionsOnClick(TileData clickedTile)
        {
            if (clickedTile.HasBall)
            {
                if (_currentSelectedTile != null)
                {
                    OnBallSelected?.Invoke(_currentSelectedTile.Position, false);
                }
                _currentSelectedTile = clickedTile;
                OnBallSelected?.Invoke(_currentSelectedTile.Position, true);
            }
            else if (!clickedTile.HasBall && _currentSelectedTile != null)
            {
                if (_pathfinder.TryFindPath(_currentSelectedTile.Position, clickedTile.Position))
                {
                    _gridController.MoveBall(_currentSelectedTile.Position, clickedTile.Position);
                    OnBallMoved?.Invoke();
                    _currentSelectedTile = null;
                    
                }
            }
        }
    }
}