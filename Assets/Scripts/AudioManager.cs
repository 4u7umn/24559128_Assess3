using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip introMusic;
    public AudioClip normalGhostMusic;

    void Start()
    {
        audioSource.clip = introMusic;
        audioSource.Play();

        Invoke(nameof(PlayNormalGhostMusic), Mathf.Min(introMusic.length, 3f));
    }

    void PlayNormalGhostMusic()
    {
        audioSource.clip = normalGhostMusic;
        audioSource.loop = true;
        audioSource.Play();
    }
}