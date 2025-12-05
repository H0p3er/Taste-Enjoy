using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

public class SFXSystem : MonoBehaviour
{

    [SerializeField] protected Dictionary<string,AudioSource> _audioSource = new ();
    [SerializeField] protected AudioLibrarySO _audioLibrary;


    private void Start()
    {
        if (_audioLibrary != null) LoadAudioSourceFromLibrary(_audioLibrary);

    }

/*    public virtual void LoadAudioLibrary(string address)
    {
        ScriptableObjectLoader.Load<AudioLibrarySO>(address,
            (result) => {
                *//*Debug.Log(gameObject.name +" Load successful: " + result.name);*//*
                _audioLibrary = result;
                LoadAudioSourceFromLibrary(result);
            },

            () => {
                *//*Debug.LogError(gameObject.name + " Load failed!");  *//*      
            }
        );

*//*
        if (_audioLibrary == null) Debug.Log("Library is Null");*//*
    }
*/

    private void LoadAudioSourceFromLibrary(AudioLibrarySO audioLibrary)
    {
        foreach (var item in audioLibrary.GetAllAudio())
        {
        /*    Debug.Log("Contain:" + item.name);*/
            if (!_audioSource.TryGetValue(item.name, out AudioSource value))
            {
                AudioSource audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.enabled = true;
                audioSource.clip = item.clip;
                audioSource.volume = item.multiplyVolume;
                audioSource.loop = item.loop;
                audioSource.outputAudioMixerGroup = item.audioMixerGroup;
                audioSource.Stop();
                _audioSource.Add(item.name, audioSource);
            }
        };
    }

    private void OnDestroy()
    {
        foreach (var item in _audioSource)
        {
            Destroy(item.Value);
        }
    }

    public void PlayAllSound()
    {
        foreach (var item in _audioSource) item.Value.Play();    
    }

    /// <summary>
    /// Hàm chạy soundEffect theo tên sound
    /// </summary>
    /// <param name="soundName">Sound name</param>
    public void PlaySoundByName(string soundName)
    {
        /*Debug.Log("Play Sound:" + soundName);*/
        if (_audioSource.TryGetValue(soundName, out AudioSource sound))
        {
/*            sound.enabled = true;*/
            sound.Play();
        }
        else
        {
            Debug.Log("Not Found:" + soundName);
        }
    }


    public void StopSoundByName(string soundName)
    {
        /* Debug.Log("Stop Sound:" + soundName);*/

        if (!_audioSource.TryGetValue(soundName, out AudioSource sound)) {
            Debug.Log("Not Found:" + soundName);
            return;
        }
        
/*        sound.enabled = true;*/
        sound.Stop();
        
    }

    public void StopAllSound()
    {
        foreach (var item in _audioSource) {
            item.Value.Stop();
/*            item.Value.enabled = false;*/
        }
    }
}
