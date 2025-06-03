using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySoundHanguel : MonoBehaviour
{
    private static PlaySoundHanguel _instance;

    public static PlaySoundHanguel Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("PlaySoundHanguel");
                _instance = go.AddComponent<PlaySoundHanguel>();
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }
    public void PlaySoundFromPath(string soundPath, AudioSource audioSource, Action onComplete = null)
    {
        StartCoroutine(LoadAndPlaySound(soundPath, audioSource, onComplete));
    }

    private IEnumerator LoadAndPlaySound(string soundPath, AudioSource audioSource, Action onComplete)
    {

        // Extract the filename without extension or path
        string filename = System.IO.Path.GetFileNameWithoutExtension(soundPath);

        // Get the correct path for Resources.Load
        // Remove the path prefix up to Resources/ and the file extension
        string resourcePath = soundPath;

        // If the path contains "Resources/", extract only what comes after
        int resourcesIndex = resourcePath.IndexOf("Resources/");
        if (resourcesIndex >= 0)
        {
            resourcePath = resourcePath.Substring(resourcesIndex + 10); // +10 to skip "Resources/"
        }

        // Remove the file extension if present
        resourcePath = System.IO.Path.ChangeExtension(resourcePath, null);

        // For example, converts "Assets/Hanguel/Resources/Sounds/a.wav" to "Sounds/a"
        // or just uses "a" if the full path isn't in the expected format

        // Try to load the audio clip
        AudioClip clip = Resources.Load<AudioClip>(resourcePath);

        // If we couldn't load using the path, try just the filename as a fallback
        if (clip == null)
        {
            clip = Resources.Load<AudioClip>(filename);

            if (clip == null)
            {
                Debug.LogError($"Could not load audio clip at path: {resourcePath} or with name: {filename}");

                // Call the completion callback even if we couldn't play the sound
                onComplete?.Invoke();
                yield break;
            }
        }

        // Assign and play the clip
        audioSource.clip = clip;
        audioSource.Play();

        // Wait for the sound to finish playing
        yield return new WaitForSeconds(clip.length);

        // Execute the callback
        onComplete?.Invoke();
    }
}
