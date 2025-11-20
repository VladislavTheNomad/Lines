using System;
using UnityEngine;
using Zenject;

namespace Lines
{
    [RequireComponent (typeof(AudioSource))]
    public class SoundService : MonoBehaviour, IInitializable, IDisposable
    {
        [SerializeField] private AudioClip _selectSound;
        [SerializeField] private AudioClip _moveSound;
        [SerializeField] private AudioClip _newRecordSound;
        [SerializeField] private AudioClip _lineDisappearSound;

        private AudioSource _audioSource;
        private PlayerInputs _playerInputs;
        private LineChecker _lineChecker;
        private ScoreController _scoreController;
        private bool _isNewRecordPlayed;

        [Inject]
        public void Construct(PlayerInputs playerInputs, LineChecker lineChecker, ScoreController scoreController)
        {
            _playerInputs = playerInputs;
            _lineChecker = lineChecker;
            _scoreController = scoreController;
        }

        public void Initialize()
        {
            _audioSource = GetComponent<AudioSource>();

            _playerInputs.OnBallSelected += PlaySelectSound;
            _playerInputs.OnBallMoved += PlayBallMoveSound;
            _lineChecker.OnLinesDeleted += LinesDeleteSound;
            _scoreController.NewScoreReached += PlayNewRecordSound;
        }

        public void Dispose()
        {
            _playerInputs.OnBallSelected -= PlaySelectSound;
            _playerInputs.OnBallMoved -= PlayBallMoveSound;
            _lineChecker.OnLinesDeleted -= LinesDeleteSound;
            _scoreController.NewScoreReached -= PlayNewRecordSound;
        }

        private void PlayBallMoveSound()
        {
            Play(_moveSound);
        }

        private void PlaySelectSound(Vector2Int _, bool isSelect)
        {
            if(isSelect)
            {
                Play(_selectSound);
            }
        }

        private void LinesDeleteSound()
        {
            Play(_lineDisappearSound);
        }

        private void PlayNewRecordSound()
        {
            if (!_isNewRecordPlayed)
            {
                Play(_newRecordSound);
                _isNewRecordPlayed = true;
            }
        }

        private void Play(AudioClip clip)
        {
            _audioSource.PlayOneShot(clip);
        }

    }
}
