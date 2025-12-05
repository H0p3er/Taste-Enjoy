using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "New Audio Manager", menuName = "ScriptableObjects/Sound/AudioManager")]
/// <summary>
/// Lớp quản lý âm thanh
/// </summary>
/// <author> Nguyễn Việt Hoàn </author>
/// <modifier> Trần Thế Hưởng </modifier>
public class AudioManager : ScriptableObject
{
    [SerializeField] AudioMixer _audioMixer;

    private void SetVolume(string parameter, float volume)
    {
        float dB = Mathf.Log10(Mathf.Clamp(volume, 0.0001f, 1f)) * 20f;

        if (!_audioMixer.SetFloat(parameter, dB)) {
            Debug.Log(parameter + "Not Found");
        }   
    }

    private float GetVolume(string parameter)
    {
        if (!_audioMixer.GetFloat(parameter, out float dB))
        {
            Debug.Log(parameter + "Not Found");
            return 0f;
        }
        else
        {
            return Mathf.Clamp(Mathf.Pow(10f , dB / 20f), 0.0001f, 1f);
        }

    }

    public float GetMusicVolume() => GetVolume("MusicVolume");
    public float GetSFXVolume() => GetVolume("SFXVolume");

    public void SetMusicVolume(float v) => SetVolume("MusicVolume", v);
    public void SetSFXVolume(float v) => SetVolume("SFXVolume", v);
    public void SetUIVolume(float v) => SetVolume("UIVolume", v);
    public void SetDialogueVolume(float v) => SetVolume("DialogueVolume", v);

    public void ResetValue()
    {
        _audioMixer.ClearFloat("MusicVolume");
        _audioMixer.ClearFloat("SFXVolume");
    }
}

