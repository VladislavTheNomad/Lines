using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Zenject;

namespace Lines
{
    public class PauseUIView : MonoBehaviour, IInitializable, IDisposable
    {
        [SerializeField] private Button _retryButton;
        [SerializeField] private Button _changeButton;
        [SerializeField] private Button _exitButton;

        private GameProcessController _gameProcessController;
        private SkinService _skinService;

        [Inject]
        public void Construct(GameProcessController gameProcessController, SkinService skinService)
        {
            _gameProcessController = gameProcessController;
            _skinService = skinService;
        }

        public void Initialize()
        {
            _retryButton.onClick.AddListener(() => RetryGame());
            _exitButton.onClick.AddListener(() => ExitGame());
            _changeButton.onClick.AddListener(() => _skinService.ChangeSkinToNext());

            _gameProcessController.OnGameOver += ShowMenu;

            gameObject.SetActive(false);
        }

        public void Dispose()
        {
            _retryButton.onClick.RemoveAllListeners();
            _exitButton.onClick.RemoveAllListeners();
            _changeButton.onClick.RemoveAllListeners();

            _gameProcessController.OnGameOver -= ShowMenu;
        }

        public void ShowMenu()
        {
            gameObject.SetActive(true);
        }

        public void CloseMenu()
        {
            gameObject.SetActive(false);
        }

        public bool IsMenuActive() => gameObject.activeSelf;

        private void ExitGame()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        private void RetryGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
