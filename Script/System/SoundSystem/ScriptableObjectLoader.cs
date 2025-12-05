
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;
/*
public static class ScriptableObjectLoader
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="address"></param>
    /// <param name="onSucess">ScriptableObject</param>
    /// <param name="onFail"></param>
    public static void Load<T>(string address, UnityAction<T> onSucess, UnityAction onFail) where T : ScriptableObject
    {
        var assetLoad = Addressables.LoadAssetAsync<T>(address);
        assetLoad.Completed += handle =>
        {
            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
     *//*           Debug.Log("Loaded: " + handle.Result.name);*//*

                onSucess?.Invoke(handle.Result);
            }
            else
            {
*//*                Debug.LogError("Load failed!");*//*

                onFail?.Invoke();
            }
        };

        Addressables.Release(assetLoad);
    }

}
*/