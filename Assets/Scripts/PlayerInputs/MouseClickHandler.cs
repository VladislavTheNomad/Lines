using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

namespace Lines
{
    public class MouseClickHandler : IDisposable
    {
        private PlayerInputSystem inputActions;
        private TileManager tileManager;
        private GridController gridController;
        private TileData currentSelectedTile;

        [Inject]
        public void Construct(TileManager tileManager, GridController gridController)
        {
            this.tileManager = tileManager;
            this.gridController = gridController;
            inputActions = new PlayerInputSystem();

            inputActions.Player.MouseClick.performed += MouseClicked;
        }

        public void Dispose()
        {
            inputActions.Player.MouseClick.performed -= MouseClicked;
            inputActions.Disable();
        }

        public void GetTurnToPlayer()
        {
            inputActions.Enable();
        }

        public void EndPlayerTurn()
        {
            inputActions.Disable();
        }

        private void MouseClicked(InputAction.CallbackContext context)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
            worldPos.z = 0f;

            TileData clickedTile = tileManager.GetTileDataAt(worldPos);
            ActionsOnClick(clickedTile);
        }

        private void ActionsOnClick(TileData clickedTile)
        {
            if (clickedTile != null)
            {
                Debug.Log($"Clicked Tile: ({clickedTile.position.x}, {clickedTile.position.y}), Has Ball: {clickedTile.hasBall}, Color: {clickedTile.ballColor}");
            }
            else
            {
                Debug.Log("Clicked outside of the tilemap bounds.");
                return;
            }

            if (clickedTile.hasBall)
            {
                currentSelectedTile = clickedTile;
            }
            else if (!clickedTile.hasBall && currentSelectedTile != null)
            {
                gridController.MoveBall(currentSelectedTile.position, clickedTile.position);
                currentSelectedTile = null;
            }
        }
    }
}
