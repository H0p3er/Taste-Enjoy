using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;


public class GameSettingScreen : UINavigator
{

    [SerializeField] GameManager _gameManager;
    [SerializeField] CanvasGroup _gameSettingCanvas;
    public Toggle fullScreenToggle;
    // Start is called before the first frame update
    /*    void Start()
        {
            fullScreenToggle.isOn = PlayerPrefs.GetInt("isFullscreen", 1) == 1;

            if (fullScreenToggle.isOn)
            {
                SetFullScreenMode();
            }
            else
            {
                SetWindowedMode();
            }
            fullScreenToggle.isOn = Screen.fullScreenMode == FullScreenMode.FullScreenWindow;

            InitVolume();
        }*/

    private void OnEnable()
    {
        _gameManager.gameState += OnGameStateChange;
    }

    private void OnDisable()
    {
        _gameManager.gameState -= OnGameStateChange;
    }


    private void OnGameStateChange(GameState arg0)
    {
        switch (arg0)
        {
            case GameState.Setting:
                OnActive();
                break;
            default:
                OnUnactive();
                break;
        }
    }


    public override void OnActive()
    {
        FadeInCanvas(_gameSettingCanvas);
    }

    public override void OnUnactive()
    {
        FadeOutCanvas(_gameSettingCanvas);
    }

    public void OnFullScreenToggleChanged(bool isFullscreen)
    {
        if (isFullscreen)
        {
            SetFullScreenMode();
        }
        else
        {
            SetWindowedMode();
        }
        PlayerPrefs.SetInt("isFullscreen", isFullscreen ? 1 : 0);
    }
    void SetFullScreenMode()
    {
        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
    }
    void SetWindowedMode()
    {
        Screen.fullScreenMode = FullScreenMode.Windowed;
        Screen.SetResolution(1920 * 2 / 3, 1080 * 2 / 3, false);
    }

}
