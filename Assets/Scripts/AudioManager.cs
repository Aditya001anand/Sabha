using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;   // For background music (e.g., when moving)
    public AudioSource ambienceSource; // --- ADDED: For background environmental sounds ---
    public AudioSource voiceSource;   // For voice lines and one-shot sound effects

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // --- Music Methods ---
    public void PlayMusic(AudioClip musicClip)
    {
        if (musicClip != null)
        {
            musicSource.clip = musicClip;
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    // --- ADDED: Ambience Methods ---
    public void PlayAmbience(AudioClip ambienceClip)
    {
        if (ambienceClip != null)
        {
            ambienceSource.clip = ambienceClip;
            ambienceSource.Play();
        }
    }

    public void StopAmbience()
    {
        ambienceSource.Stop();
    }


    // --- Sound/Voice Methods ---
    public void PlaySound(AudioClip soundClip)
    {
        if (soundClip != null)
        {
            voiceSource.PlayOneShot(soundClip);
        }
    }

    public void StopSound()
    {
        voiceSource.Stop();
    }
    public void StopAll()
    {
        voiceSource.Stop();
        ambienceSource.Stop(); 
       musicSource.Stop();
    }
}