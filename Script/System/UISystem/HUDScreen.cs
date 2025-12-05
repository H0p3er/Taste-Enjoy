using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HUDScreen : UINavigator
{
    [SerializeField] CanvasGroup _HUDCanvas;
    [SerializeField] GameManager _gameManager;
    private void Start()
    {
        OnActive();
    }

    private void OnEnable()
    {
        _gameManager.gameState += OnChangeGameState;
    }

    private void OnDisable()
    {
        _gameManager.gameState -= OnChangeGameState;
    }

    private void OnChangeGameState(GameState state)
    {
        Time.timeScale = 1f;
        switch (state)
        {
            case GameState.Menu:
                break;
            case GameState.Pause:
                OnUnactive();
                break;
            case GameState.Playing:
                OnActive();
                break;
            case GameState.GameOver:
                break;
        }
    }

    public override void OnActive()
    {
        FadeInCanvas(_HUDCanvas);
    }

    public override void OnUnactive()
    {
        FadeOutCanvas(_HUDCanvas);
    }

}
