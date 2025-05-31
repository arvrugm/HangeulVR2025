using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Singleton pattern to access GameManager from anywhere
    public static GameManager Instance { get; private set; }
    private const int MAX_SAVE_SLOTS = 3;

    // Current game state
    public enum GameState { Menu, Playing, Paused, GameOver }
    public GameState currentState = GameState.Menu;

    // private PersistentXRManager xrManager;

    // Scene loading settings
    [SerializeField] private bool useLoadingScreen = false;
    // [SerializeField] private string loadingSceneName = "LoadingScene";

    // Track loaded scenes
    private List<string> loadedScenes = new List<string>();
    public List<List<HangulData>> listOfListHangulData = new List<List<HangulData>>();

    public List<HangulData> listOfHangulVowelData = new List<HangulData>();
    public List<HangulData> listOfHangulKonsonanData = new List<HangulData>();

    public List<UserGameData> listUserGameData = new List<UserGameData>();
    public int currentSelectedSlotGame = 0;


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
        InitializeUserGameData();
        InitializeHangulData();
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
    public bool HasSaveData(int slot)
    {
        if (slot < 0 || slot >= MAX_SAVE_SLOTS) return false;
        return PlayerPrefs.GetInt($"Slot{slot}_HasData", 0) == 1;
    }

    public UserGameData LoadUserGameData(int slot)
    {
        if (slot < 0 || slot >= MAX_SAVE_SLOTS)
        {
            Debug.LogError("Invalid save slot: " + slot);
            return new UserGameData();
        }

        string prefix = $"Slot{slot}_";

        if (!HasSaveData(slot))
        {
            Debug.Log($"No save data in slot {slot}");
            return new UserGameData();
        }

        UserGameData data = new UserGameData();
        data.playerName = PlayerPrefs.GetString(prefix + "PlayerName", "");
        data.completionDate = PlayerPrefs.GetString(prefix + "CompletionDate", "");
        data.level = PlayerPrefs.GetInt(prefix + "Level", 0);
        data.score = PlayerPrefs.GetInt(prefix + "Score", 0);
        data.hasData = true;

        return data;
    }

    public void SaveUserGameData(string playerName, int level, int score)
    {

        UserGameData data = new UserGameData(playerName, level, score, true);

        string prefix = $"Slot{currentSelectedSlotGame}_";
        PlayerPrefs.SetString(prefix + "PlayerName", data.playerName);
        PlayerPrefs.SetString(prefix + "CompletionDate", data.completionDate);
        PlayerPrefs.SetInt(prefix + "Level", data.level);
        PlayerPrefs.SetInt(prefix + "Score", data.score);
        PlayerPrefs.SetInt(prefix + "HasData", 1); // Mark slot as used

        PlayerPrefs.Save();
        Debug.Log($"Saved to slot {currentSelectedSlotGame}: {playerName} completed level {level} with score {score}");
    }

    void InitializeUserGameData()
    {
        for (int i = 0; i < MAX_SAVE_SLOTS; i++)
        {
            UserGameData userGameData = LoadUserGameData(i);
            listUserGameData.Add(userGameData);
        }
    }

    void InitializeHangulData()
    {
        // Create basic vowels (모음)
        CreateBasicVowelData();
        CreateBasilKonsonanData();
    }

    void CreateBasilKonsonanData()
    {
        CreateKonsonan_Silent();
        CreateKonsonan_GE();
        CreateKonsonan_NE();
        CreateKonsonan_DE();
        CreateKonsonan_RE();
        listOfListHangulData.Add(listOfHangulKonsonanData);
    }

    void CreateBasicVowelData()
    {
        CreateVowel_A();
        CreateVowel_EO();
        CreateVowel_O();
        CreateVowel_U();
        CreateVowel_EU();
        CreateVowel_I();
        listOfListHangulData.Add(listOfHangulVowelData);
    }


    void CreateVowel_A()
    {
        HangulData a = new HangulData(
            "ㅏ",
            "Resources/Hanguel/Sounds/a.wav",
            "Resources/Hanguel/Images/a.png",
            5);
        List<Stroke> listStroke = new List<Stroke>(){
             new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 1.3f, 3.2f), new Vector3(0, 0.5f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .3f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 0.9f, 3.2f), new Vector3(0.12f, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }
        };
        a.strokes = listStroke;

        listOfHangulVowelData.Add(a);
    }
    void CreateVowel_EO()
    {
        HangulData a = new HangulData(
            "ㅓ",
            "Resources/Hanguel/Sounds/eo.wav",
            "Resources/Hanguel/Images/eo.png",
            5);
        List<Stroke> listStroke = new List<Stroke>(){
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 1.3f, 3.2f), new Vector3(0, 0.5f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .3f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.12f, 0.9f, 3.2f), new Vector3(0, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }
        };
        a.strokes = listStroke;

        listOfHangulVowelData.Add(a);
    }

    void CreateVowel_O()
    {
        HangulData a = new HangulData(
            "ㅗ",
            "Resources/Hanguel/Sounds/o.wav",
            "Resources/Hanguel/Images/o.png",
            5);
        List<Stroke> listStroke = new List<Stroke>(){
         new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 1.3f, 3.2f), new Vector3(0, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .3f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.4f, 0.9f, 3.2f), new Vector3(0.4f, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }
        };
        a.strokes = listStroke;

        listOfHangulVowelData.Add(a);
    }

    void CreateVowel_U()
    {
        HangulData a = new HangulData(
            "ㅜ",
            "Resources/Hanguel/Sounds/u.wav",
            "Resources/Hanguel/Images/u.png",
            5);
        List<Stroke> listStroke = new List<Stroke>(){
         new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.4f, 0.9f, 3.2f), new Vector3(0.4f, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .3f,
            isCircle = false,
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 0.9f, 3.2f), new Vector3(0, 0.5f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }
        };
        a.strokes = listStroke;

        listOfHangulVowelData.Add(a);
    }


    void CreateVowel_EU()
    {
        HangulData a = new HangulData(
            "ㅡ",
            "Resources/Hanguel/Sounds/eu.wav",
            "Resources/Hanguel/Images/eu.png",
            5);
        List<Stroke> listStroke = new List<Stroke>(){
         new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.4f, 0.9f, 3.2f), new Vector3(0.4f, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .3f,
            isCircle = false,
        },
        };
        a.strokes = listStroke;

        listOfHangulVowelData.Add(a);
    }

    void CreateVowel_I()
    {
        HangulData a = new HangulData(
            "ㅣ",
            "Resources/Hanguel/Sounds/i.wav",
            "Resources/Hanguel/Images/i.png",
            5);
        List<Stroke> listStroke = new List<Stroke>(){
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 1.3f, 3.2f), new Vector3(0, 0.5f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .3f,
            isCircle = false
        },
        };
        a.strokes = listStroke;

        listOfHangulVowelData.Add(a);
    }


    void CreateKonsonan_Silent()
    {

        HangulData a = new HangulData(
                   "ㅇ",
                   "Resources/Hanguel/Sounds/o.wav",
                   "Resources/Hanguel/Images/o.png",
                   5);
        List<Stroke> listStroke = new List<Stroke>(){
         new Stroke()
        {

            drawDuration = 2f,
            drawDelay = .3f,
            isCircle = true,
            circleData = new CircleData(){
                center = new Vector3(0,1, 3.2f),
                radiusX = 0.29f,
                radiusY = 0.28f,
                startAngle = 0f,
                endAngle = 360f,
                segments = 36,
            }
        }
        };
        a.strokes = listStroke;
        listOfHangulKonsonanData.Add(a);
    }

    void CreateKonsonan_GE()
    {

        HangulData a = new HangulData(
                   "ㅇ",
                   "Resources/Hanguel/Sounds/o.wav",
                   "Resources/Hanguel/Images/o.png",
                   5);
        List<Stroke> listStroke = new List<Stroke>(){
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 1.3f, 3.2f), new Vector3(0.285f, 1.3f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .3f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0.285f, 1.3f, 3.2f), new Vector3(0.285f, 0.85f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }
       };
        a.strokes = listStroke;
        listOfHangulKonsonanData.Add(a);
    }

    void CreateKonsonan_NE()
    {

        HangulData a = new HangulData(
                   "ㅇ",
                   "Resources/Hanguel/Sounds/o.wav",
                   "Resources/Hanguel/Images/o.png",
                   5);
        List<Stroke> listStroke = new List<Stroke>(){
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 1.3f, 3.2f), new Vector3(-0.285f, 0.85f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .3f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 0.85f, 3.2f), new Vector3(0.285f, 0.85f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }
       };
        a.strokes = listStroke;
        listOfHangulKonsonanData.Add(a);
    }

    void CreateKonsonan_DE()
    {

        HangulData a = new HangulData(
                   "ㅇ",
                   "Resources/Hanguel/Sounds/o.wav",
                   "Resources/Hanguel/Images/o.png",
                   5);
        List<Stroke> listStroke = new List<Stroke>(){
            new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 1.3f, 3.2f), new Vector3(0.285f, 1.3f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .3f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 1.3f, 3.2f), new Vector3(-0.285f, 0.85f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .2f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 0.85f, 3.2f), new Vector3(0.285f, 0.85f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }
       };
        a.strokes = listStroke;
        listOfHangulKonsonanData.Add(a);
    }

    void CreateKonsonan_RE()
    {

        HangulData a = new HangulData(
                   "ㅇ",
                   "Resources/Hanguel/Sounds/o.wav",
                   "Resources/Hanguel/Images/o.png",
                   5);
        List<Stroke> listStroke = new List<Stroke>(){
           new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 1.3f, 3.2f), new Vector3(0.285f, 1.3f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .3f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0.285f, 1.3f, 3.2f), new Vector3(0.285f, 1.075f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        },
            new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 1.075f, 3.2f), new Vector3(0.285f, 1.075f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .2f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 1.075f, 3.2f), new Vector3(-0.285f, 0.85f, 3.2f) },
            drawDuration = 1f,
            drawDelay = .2f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.285f, 0.85f, 3.2f), new Vector3(0.285f, 0.85f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }

       };
        a.strokes = listStroke;
        listOfHangulKonsonanData.Add(a);
    }
}


public class Stroke
{
    public Vector3[] points;
    public float drawDuration = 0.5f;
    public float drawDelay = 2f;
    public bool isCircle = false;
    public CircleData circleData;
}

// The existing CircleData class you provided

public class CircleData
{
    public Vector3 center = Vector3.zero;
    public float radiusX = 0.2f;
    public float radiusY = 0.3f;
    public float startAngle = 0f;
    public float endAngle = 360f;
    public int segments = 36;
}


public class HangulData
{
    // Character information
    public string hangulWord;
    public string soundPath;
    public string imagePath;
    public bool isLearned;
    public int coinBonus;
    public Vector2 imageSize;
    public List<Stroke> strokes = new List<Stroke>();

    // Constructor with required fields
    public HangulData(string hangulWord, string soundPath, string imagePath, int coinBonus = 10, Vector2 imageSize = new Vector2())
    {
        this.hangulWord = hangulWord;
        this.soundPath = soundPath;
        this.imagePath = imagePath;
        this.isLearned = false;
        this.coinBonus = coinBonus;
        this.imageSize = imageSize;
    }

    public int MarkAsLearned()
    {
        if (!isLearned)
        {
            isLearned = true;
            return coinBonus;
        }
        return 0; // No bonus if already learned
    }

}


public class UserGameData
{
    public string playerName;
    public string completionDate;
    public int level;
    public int score;

    public bool hasData;

    public UserGameData()
    {
        playerName = "";
        completionDate = "";
        level = 0;
        score = 0;
        hasData = false;
    }

    public UserGameData(string name, int levelNumber, int playerScore, bool hasDataParam)
    {
        playerName = name;
        level = levelNumber;
        score = playerScore;
        hasData = hasDataParam;
        completionDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm");
    }
}
