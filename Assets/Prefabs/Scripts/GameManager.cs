using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Singleton pattern to access GameManager from anywhere
    public static GameManager Instance { get; private set; }

    // Current game state
    public enum GameState { Menu, Playing, Paused, GameOver }
    public GameState currentState = GameState.Menu;
    // private PersistentXRManager xrManager;

    // Scene loading settings
    [SerializeField] private bool useLoadingScreen = false;
    // [SerializeField] private string loadingSceneName = "LoadingScene";

    // Track loaded scenes
    private List<string> loadedScenes = new List<string>();

    // Awake is called when the script instance is being loaded
    private void Awake()
    {
        // Singleton pattern implementation
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }



    // Load a scene additively (keeps current scene loaded)
    public void LoadSceneAdditive(string sceneName)
    {
        if (!loadedScenes.Contains(sceneName))
        {
            StartCoroutine(LoadSceneAdditiveAsync(sceneName));
        }
    }

    // Unload a scene
    public void UnloadScene(string sceneName)
    {
        if (loadedScenes.Contains(sceneName))
        {
            StartCoroutine(UnloadSceneAsync(sceneName));
        }
    }

    // Switch to a new scene (unloads current scene)
    // Modified SwitchScene method to include player positioning
    public void SwitchSceneToPosition(string sceneName, string spawnPointName)
    {
        StartCoroutine(SwitchSceneToPositionAsync(sceneName, spawnPointName));
    }

    // Coroutine to load scene additively
    private IEnumerator LoadSceneAdditiveAsync(string sceneName)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

        while (!asyncLoad.isDone)
        {
            // You can report loading progress here if needed
            yield return null;
        }

        loadedScenes.Add(sceneName);
    }

    // Coroutine to unload scene
    private IEnumerator UnloadSceneAsync(string sceneName)
    {
        AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(sceneName);

        while (!asyncUnload.isDone)
        {
            yield return null;
        }

        loadedScenes.Remove(sceneName);
    }

    // Coroutine to switch scenes with optional loading screen
    private IEnumerator SwitchSceneToPositionAsync(string sceneName, string spawnPointName)
    {
        // Similar to SwitchSceneAsync but with positioning
        // Show loading screen if enabled
        if (useLoadingScreen)
        {
            // yield return StartCoroutine(LoadSceneAdditiveAsync(loadingSceneName));
            yield return null;
        }

        // Unload all currently loaded scenes except the loading scene
        foreach (string scene in loadedScenes.ToArray())
        {
            // if (scene != loadingSceneName)
            // {
            yield return StartCoroutine(UnloadSceneAsync(scene));
            // }
        }

        // Load the new scene
        yield return StartCoroutine(LoadSceneAdditiveAsync(sceneName));

        // Find the spawn point in the new scene
        yield return null; // Wait a frame for scene to initialize

        GameObject spawnPoint = GameObject.Find(spawnPointName);
        if (spawnPoint != null && PersistentXRManager.Instance != null)
        {
            // Access the XR System through its static Instance property
            // PersistentXRManager.Instance.RepositionXROrigin(spawnPoint.transform);
        }

        // Unload the loading scene if it was used
        // if (useLoadingScreen && loadedScenes.Contains(loadingSceneName))
        // {
        //     yield return StartCoroutine(UnloadSceneAsync(loadingSceneName));
        // }

        // Update game state
        currentState = GameState.Playing;
    }

    // Change the game state
    public void ChangeState(GameState newState)
    {
        currentState = newState;

        switch (newState)
        {
            case GameState.Menu:
                // Handle menu state
                Time.timeScale = 1;
                break;
            case GameState.Playing:
                // Handle playing state
                Time.timeScale = 1;
                break;
            case GameState.Paused:
                // Handle paused state
                Time.timeScale = 0;
                break;
            case GameState.GameOver:
                // Handle game over state
                Time.timeScale = 0;
                break;
        }
    }


}
