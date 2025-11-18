using UnityEngine;

public class SimpleBackgroundMusic : MonoBehaviour
{
    private AudioSource audioSource1;
    private AudioSource audioSource2;

    void Start()
    {
        // Try to play both sounds on start
        PlayTwoSounds("BackgroundSounds/bird", "BackgroundSounds/wind"); // Change these paths
    }

    public void PlayTwoSounds(string audioPath1, string audioPath2)
    {
        Debug.Log("=== LOADING FIRST AUDIO ===");
        PlaySingleSound(ref audioSource1, audioPath1, "Audio 1", 0.2f);

        Debug.Log("=== LOADING SECOND AUDIO ===");
        PlaySingleSound(ref audioSource2, audioPath2, "Audio 2", 0.55f);
    }

    private void PlaySingleSound(ref AudioSource audioSource, string audioPath, string debugName, float volume)
    {
        Debug.Log($"{debugName} - Trying to load: {audioPath}");

        // Load audio from Resources
        AudioClip clip = Resources.Load<AudioClip>(audioPath);

        if (clip == null)
        {
            Debug.LogError($"{debugName} - Audio clip not found at path: {audioPath}");
            Debug.LogError($"{debugName} - Make sure file is in: Assets/Resources/{audioPath}");
            return;
        }

        Debug.Log($"{debugName} - Audio clip loaded successfully: {clip.name}");
        Debug.Log($"{debugName} - Clip length: {clip.length} seconds");

        // Create AudioSource if needed
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        // Setup and play
        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.volume = volume;
        audioSource.Play();

        Debug.Log($"{debugName} - Audio should be playing now!");
        Debug.Log($"{debugName} - IsPlaying: {audioSource.isPlaying}");
    }

    public void StopSound()
    {
        StopFirstAudio();
        StopSecondAudio();
    }

    public void StopFirstAudio()
    {
        if (audioSource1 != null)
        {
            audioSource1.Stop();
            Debug.Log("First audio stopped");
        }
    }

    public void StopSecondAudio()
    {
        if (audioSource2 != null)
        {
            audioSource2.Stop();
            Debug.Log("Second audio stopped");
        }
    }
}
