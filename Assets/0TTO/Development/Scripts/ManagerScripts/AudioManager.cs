using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    #region Singleton
    private static AudioManager _instance;
    public static AudioManager Instance
    {
        get
        {
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {

            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;

        }
    }
    #endregion

    private AudioSource _audioSource;
    [SerializeField] private List<AudioClip> _cliplist;

    private void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    public void Play(AudioClipType audioClipType)
    {
        _audioSource.clip = _cliplist[(int)audioClipType];
        _audioSource.Play();
    }
    public void SetVolume(float volume)
    {
        _audioSource.volume = volume;
    }
    public void SetPitch(float pitch)
    {
        _audioSource.pitch = pitch;
    }
}
public enum AudioClipType
{
    Click,
    //Collect,
    //LevelComplete
}
