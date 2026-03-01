using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Lines
{
    public class PlayerInputs : IDisposable
    {
        public event Action OnBallMoved;
        public event Action<Vector2Int, bool> OnBallSelected;

        private PlayerInputSystem _inputActions;
        private TileGridService _tileGridService;
        private GridController _gridController;
        private TileData _currentSelectedTile;
        private Pathfinder _pathfinder;
        private PauseUIView _pauseUI;

        [Inject]
        public void Construct(GridController gridController, Pathfinder pathfinder, PauseUIView pauseUI, TileGridService tileGridService)
        {
            _gridController = gridController;
            _pathfinder = pathfinder;
            _pauseUI = pauseUI;
            _tileGridService = tileGridService;

            _inputActions = new PlayerInputSystem();

            _inputActions.Player.ExitButton.performed += PauseButtonClicked;
        }        

        public void Dispose()
        {
            _inputActions.Player.ExitButton.performed -= PauseButtonClicked;
            _inputActions.Disable();
        }

        public void GetTurnToPlayer()
        {
            _tileGridService.SetGridActive(true);
            _inputActions.Player.Enable();
        }

        public void EndPlayerTurn()
        {
            _tileGridService.SetGridActive(false);
            _inputActions.Player.Disable();
        }

        private void PauseButtonClicked(InputAction.CallbackContext context)
        {
            if (!_pauseUI.IsMenuActive())
            {
                _tileGridService.SetGridActive(false);
                _pauseUI.ShowMenu();
            }
            else
            {
                _tileGridService.SetGridActive(true);
                _pauseUI.CloseMenu();
            }
        }

        public void ActionsOnClick(TileData clickedTile)
        {
            switch (clickedTile.HasBall)
            {
                case true:
                {
                    if (_currentSelectedTile != null)
                    {
                        OnBallSelected?.Invoke(_currentSelectedTile.Position, false);
                    }
                    _currentSelectedTile = clickedTile;
                    OnBallSelected?.Invoke(_currentSelectedTile.Position, true);
                    break;
                }
                case false when _currentSelectedTile != null:
                {
                    if (!_pathfinder.TryFindPath(_currentSelectedTile.Position, clickedTile.Position)) return;
                
                    _gridController.MoveBall(_currentSelectedTile.Position, clickedTile.Position);
                    OnBallMoved?.Invoke();
                    _currentSelectedTile = null;
                    break;
                }
            }
        }
    }
}