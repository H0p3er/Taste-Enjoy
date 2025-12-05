using System;
using UnityEngine;

public class TutorialScreen : UINavigator
{
    [SerializeField] CanvasGroup _menuCanvas;
    [SerializeField] GameManager _gameManager;
    private void Start()
    {
        FadeInCanvas(_menuCanvas);
    }

    private void OnEnable()
    {
        _gameManager.gameState += OnGameStateChange;
    }

    private void OnDisable()
    {
        _gameManager.gameState -= OnGameStateChange;
    }

    private void OnGameStateChange(GameState gameState)
    {
        switch (gameState)
        {
            case GameState.Menu:
                OnActive();
                break;
            case GameState.Setting:
                OnUnactive();
                break;
        }
    }

    public override void OnActive()
    {
        FadeInCanvas(_menuCanvas);
    }

    public override void OnUnactive()
    {
        FadeOutCanvas(_menuCanvas);
    }

}