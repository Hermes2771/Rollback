using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.Audio;

[Serializable]
public class AudioDict
{
    public List<string> names = new List<string>();
    public List<AudioClip> clips = new List<AudioClip>();
    public Dictionary<string, AudioClip> pairs = new Dictionary<string, AudioClip>();

    public AudioDict(List<string> names, List<AudioClip> clips)
    {
        this.names = names;
        this.clips = clips;
    }

    public void InitalizeDict()
    {
        Dictionary<string, AudioClip> temp = new Dictionary<string, AudioClip>();

        for (int i = 0; i < names.Count; i++)
        {
            temp.Add(names[i], clips[i]);
        }

        this.pairs = temp;
    }
}
public class AudioHandler : MonoBehaviour
{
    public AudioDict audio_dict;
    [SerializeField] private AudioMixer audio_mixer;
    static private AudioHandler instance;

    void Awake()
    {
        DDOL();
        audio_dict.InitalizeDict();
    }

    void DDOL()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public void PlaySFX(Vector3 pos, string audio_name)
    {
        try
        {
            audio_mixer.GetFloat("SFXVolume", out float volume);
            Debug.Log("SFX Volume");
            AudioSource.PlayClipAtPoint(audio_dict.pairs[audio_name], pos, volume + 15f);
        }
        catch (Exception)
        {
            Debug.Log("Error playing sfx!");
        }
    }
}
