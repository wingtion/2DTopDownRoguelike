using UnityEngine;

public class GameMusic : MonoBehaviour
{
    [Header("Music Settings")]
    public AudioClip backgroundMusic;
    [Range(0f, 1f)] public float volume = 0.5f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        if (backgroundMusic != null)
        {
            audioSource.clip = backgroundMusic;
            audioSource.volume = volume;
            audioSource.loop = true; 
            audioSource.playOnAwake = true;
            audioSource.Play();
        }
    }

    void Update()
    {
        if (audioSource != null)
        {
            audioSource.volume = volume;
        }
    }
}