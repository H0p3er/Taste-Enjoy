
using System;
using System.Collections.Generic;

#if UNITY_EDITOR
    using UnityEditor;
#endif

using UnityEngine;

[CreateAssetMenu(fileName ="Scene_",menuName = "ScriptableObjects/NewSceneGroup")]
public class SceneGroupSO : ScriptableObject, IEquatable<SceneGroupSO>
{
    public enum Priority
    {
        Core,
        Other
    }

    [SerializeField] GameScene scene;

    #if UNITY_EDITOR
        [SerializeField] SceneAsset _instance;
    #endif


    [SerializeField] List<SceneGroupSO> _nextScene = new ();

    [SerializeField] Priority _priority;

    public string GetName() => scene.ToString();

    public List<SceneGroupSO> GetNext() => _nextScene;

    public Priority GetPriority() => _priority;

    public bool Equals(string other)
    {
        return scene.ToString().Trim().Equals(other.Trim());
    }

    public bool Equals(SceneGroupSO other)
    {
        return scene.ToString().Trim().Equals(other.name.Trim());
    }
}

public enum GameScene
{
    Scene_Bootstrap,
    Scene_MainMenu,
    Scene_Gameplay_1,
    Scene_Gameplay_2,
    Scene_Gameplay_3,
}