using DG.Tweening;
using DG.Tweening.Core.Easing;
using System;
using UnityEngine;
using UnityEngine.UI;

public class GamePauseScreen : UINavigator
{
    [SerializeField] InputReader _inputReader;

    [SerializeField] CanvasGroup _pauseScreen;
    [SerializeField] GameManager _gameManager;
    bool _isPlaying;
    private void OnEnable()
    {
        _inputReader.Esc += OnEsc;
    }

    private void OnDisable()
    {
        _inputReader.Esc -= OnEsc;
    }

    private void Start()
    {
        _isPlaying = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEsc()
    {
        if (_isPlaying)
        {
            _isPlaying = false;
            OnPause();

        } else
        {
            _isPlaying = true;
            OnContinue();      
        }


    }

    public void OnContinue()
    {
        Time.timeScale = 1f;

        Sequence sequence = DOTween.Sequence();

        sequence
            .Append(FadeOutCanvas(_pauseScreen)).
            OnComplete(() => {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                _gameManager.Playing();            
            }
        );
  

    }

    public void OnPause()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.
            OnStart(() => {
                _gameManager.Pause();
            })
            .Append(FadeInCanvas(_pauseScreen))
            .OnComplete(() => {    
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;

            }
        );
    }

}