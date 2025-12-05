using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Entities.UniversalDelegates;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


public class SceneLoader : MonoBehaviour {
    public Action<bool,float> sceneLoadProgess = delegate { };
    public static SceneLoader instance;
    [SerializeField] GameManager gameManager;

    [SerializeField] SceneGroupSO _currentScene;

    [SerializeField] Dictionary<string, AsyncOperation> _asyncLoad = new();

    [SerializeField] Dictionary<string, AsyncOperation> _asyncUnload = new();

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(instance);
        }
        instance = this;

    }

    private void Start()
    {
        StartCoroutine(SwitchScene(GameScene.Scene_MainMenu.ToString()));
    }
    public void OnEnable()
    {
        if (gameManager  !=  null)
            gameManager.gameScene += HandleGameScene;
    }


    public void OnDisable()
    {
        if (gameManager != null)
            gameManager.gameScene -= HandleGameScene;
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }

    private void HandleGameScene(GameScene scene)
    {
        StartCoroutine(SwitchScene(scene.ToString())); 
    }


    /// <summary>
    /// Thay đổi Scene theo tên
    /// </summary>
    /// <param name="sceneName"></param>
    private IEnumerator SwitchScene(string sceneName)
    {
        SceneGroupSO nextScene = _currentScene.GetNext().Find(item => item.Equals(sceneName));

        if (nextScene == null)
        {
            Debug.Log("Scene Not Found");
            yield break;
        }

        if (!_asyncLoad.ContainsKey(sceneName)) 
        {
            Debug.Log("PreLoad Scene");
            yield return PreloadSceneAsync(sceneName);
        } 

        Debug.Log("Load Scene");
        yield return LoadCurrentScene(sceneName);

        Debug.Log("Unload Scene");
        yield return UnloadCurrentScene();


        _currentScene = nextScene;
    }
    /// <summary>
    /// Unload scene hiện tại
    /// </summary>
    private IEnumerator UnloadCurrentScene()
    {
        if (_currentScene.GetPriority() != SceneGroupSO.Priority.Core)
        {        
            AsyncOperation asyncOperation = SceneManager.UnloadSceneAsync(_currentScene.GetName());

            while (!asyncOperation.isDone) { 
                yield return null;
            }

        }
    }


    private IEnumerator LoadCurrentScene(string sceneName)
    {
    
        bool flag = _asyncLoad.TryGetValue(sceneName, out AsyncOperation async);

        if (flag)
        {
            async.allowSceneActivation = true;

            while (!async.isDone)
            {
                yield return null;
            }

            _asyncLoad.Remove(sceneName);
        }
        else
        {
            Debug.Log("No Scene");
            yield break;
        }
    }

    /// <summary>
    /// Preload những sync chưa có trong cache
    /// </summary>
    private IEnumerator PreloadSceneAsync()
    {
        List<SceneGroupSO> nextScene = GetSceneToLoad();

        for (int i = 0; i < nextScene.Count; i++)
        {
            AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(nextScene[i].GetName(), LoadSceneMode.Additive);

            asyncOperation.allowSceneActivation = false;

            yield return asyncOperation;

            _asyncLoad.Add(nextScene[i].GetName(), asyncOperation);

        }
    }

    /// <summary>
    /// Preload những sync chưa có trong cache
    /// </summary>
    private IEnumerator PreloadSceneAsync(string sceneName)
    {
        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        asyncOperation.allowSceneActivation = false;

        while (asyncOperation.progress < 0.9f) {
            yield return null;
        }

        _asyncLoad.Add(sceneName, asyncOperation);

    }





    /// <summary>
    /// Lấy những scene tiếp theo mà chưa được load sẵn ở Cache
    /// </summary>
    /// <returns></returns>
    private List<SceneGroupSO> GetSceneToLoad()
    {
        return _currentScene.
            GetNext().
            Where(item => !_asyncLoad.ContainsKey(item.name)).
            ToList();
    }

/*    /// <summary>
    /// Lấy scene từ cache
    /// </summary>
    /// <param name="sceneName"></param>
    /// <returns></returns>
    private bool ActiveSceneFromCache(string sceneName)
    {
        
        if (flag) {
            async.allowSceneActivation = true;
        } else
        {
            Debug.Log("No Scene");
        }


        if (async.isDone)
        {
            _asyncLoad.Remove(sceneName);
            return true;
        }
        else
        {
            return false;
        }
    }*/

    /// <summary>
    /// Chờ cho việc đồng bộ load scene
    /// </summary>
    /// <returns></returns>
    private IEnumerator HandleAsync()
    {
        bool flag = ProgressCheck(out float progess);

        while (flag)
        {
            sceneLoadProgess.Invoke(flag,progess);
            yield return null;
        }

    }

    /// <summary>
    /// Kiểm tra xem trong cache còn scene nào chưa load xong
    /// </summary>
    /// <param name="progess"></param>
    /// <returns></returns>
    private bool ProgressCheck(out float progess)
    {
        float result = 0f;
        bool flag = true;

        foreach (var item in _asyncLoad)
        {
            result += item.Value.progress;

            if (flag != false && !item.Value.isDone) flag = false;
        }

        progess = Mathf.Clamp01(result / (_asyncLoad.Count * 0.9f));

        return flag;
    }

    /*    #region Singleton*/
    /*    #endregion*/
    /*
        private void DebugCache()
        {
            foreach (var item in _asyncCache)
            {
                Debug.Log(item.Key + ":" + item.Value.allowSceneActivation);
            }


        }*/

}


public class PreloadSceneTrigger : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] SceneAsset nextScene;
#endif


}

public class LoadSceneTrigger : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] SceneAsset nextScene;
#endif
}