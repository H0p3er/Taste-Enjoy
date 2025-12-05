using System;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "Sound_", menuName = "ScriptableObjects/Sound/New Sound")]
public class AudioSO : ScriptableObject
{
    public AudioClip clip;

    [Range(0f, 1f)] public float baseVolume;
 
    public float multiplyVolume = 1;

    public bool loop;

    public AudioMixerGroup audioMixerGroup;

}
