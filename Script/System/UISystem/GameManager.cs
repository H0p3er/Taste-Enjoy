using System;
using System.Collections;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;


[CreateAssetMenu(fileName = "GameManager_Ver", menuName = "ScriptableObjects/Game Manager")]
public class GameManager : ScriptableObject
{
    #region Singleton

    public UnityAction<GameState> gameState = delegate { };

    public UnityAction<GameScene> gameScene = delegate { };

    public static GameManager instance;
    private void Awake()
    {
        if (instance != null)
        {
            Destroy(instance);
        }
        instance = this;     
    }
    #endregion

    public void Retry()
    {
        gameScene.Invoke(GameScene.Scene_Gameplay_1);
    }

    public void Menu()
    {
        gameState.Invoke(GameState.Menu);

        gameScene.Invoke(GameScene.Scene_MainMenu);

    }

    public void Play()
    {
        gameScene.Invoke(GameScene.Scene_Gameplay_1);
    }

    public void Playing()
    {
        gameState.Invoke(GameState.Playing);
    }

    public void NextLevel(GameScene scene)
    {
        /*Debug.Log("Next Level");*/
        gameScene.Invoke(scene);
    }

    public void GameOver()
    {
  /*      Debug.Log("Game Over");*/
        gameState.Invoke(GameState.GameOver);
    }

    public void Win()
    {
        /*      Debug.Log("Game Over");*/
        gameState.Invoke(GameState.Win);
    }

    public void Pause()
    {
        gameState.Invoke(GameState.Pause);
    }

    public void Setting()
    {
        gameState.Invoke(GameState.Setting);
    }

    public void Exit()
    {
        Application.Quit();
    }

}

[Serializable]
public enum GameState
{
    Menu,
    Setting,
    Pause,
    Playing,
    GameOver,
    Win,
}


