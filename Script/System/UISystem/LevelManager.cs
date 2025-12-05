using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelManager_Ver", menuName = "ScriptableObjects/New Level Manager")]
public class LevelManager : ScriptableObject
{
    public List<SceneGroupSO> level;

    public SceneGroupSO currentLevel;

    
}