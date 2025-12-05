using System;
using UnityEngine;

[CreateAssetMenu(fileName = "SoundLib_", menuName = "ScriptableObjects/Sound/New Sound Effect Library")]
public class AudioLibrarySO : ScriptableObject
{
    [SerializeField] AudioSO[] _sound = new AudioSO[6];

    /// <summary>
    /// Hàm lấy soundEffect theo tên sound
    /// </summary>
    /// <param name="soundName"></param>
    public AudioSO GetAudio(string soundName)
    {
        AudioSO sound = Array.Find(_sound, item => item.name == soundName);
        if (sound == null)
        {
            Debug.LogWarning("Sound: " + soundName + " not found");           
        } else
        {
            Debug.Log(sound.name);
        }

        return sound;
    }

    public AudioSO[] GetAllAudio() => _sound;


    public void SetSoundVolume(float volume) {
        foreach (var item in _sound)
        {
            item.multiplyVolume = volume;
        }
    }
}
