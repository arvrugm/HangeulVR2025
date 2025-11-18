using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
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

    public GameObject fadeCanvasGameObject;
    public CanvasGroup fadeCanvasCanvasGroup;

    public Action<float> OnCoinEarned;



    public string currentSceneName = "";

    public HanguelManager hanguelManager { get; private set; }


    // private PersistentXRManager xrManager;

    // Scene loading settings
    [SerializeField] private bool useLoadingScreen = false;
    // [SerializeField] private string loadingSceneName = "LoadingScene";

    // Track loaded scenes
    private List<string> loadedScenes = new List<string>();
    // public List<List<HangulData>> listOfListHangulData = new List<List<HangulData>>();

    // public List<HangulData> listOfHangulVowelData = new List<HangulData>();
    // public List<HangulData> listOfHangulKonsonanData = new List<HangulData>();

    public List<UserGameData> listUserGameData = new List<UserGameData>();
    public int currentSelectedSlotGame = 0;
    public UserGameData currentUserGameData = new UserGameData();


    // Awake is called when the script instance is being loaded
    private void Awake()
    {

        // Singleton pattern implementation
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            //IMPORTANT: ENABLE THIS WHEN YOU PLAY FROM INITIAL SCENE
            DontDestroyOnLoad(fadeCanvasGameObject);
        }
        else
        {
            Destroy(gameObject);
            //IMPORTANT: ENABLE THIS WHEN YOU PLAY FROM INITIAL SCENE
            Destroy(fadeCanvasGameObject);
        }
        SetupFadeCanvas();
        InitializeUserGameData();
        InitializeHangulData();

    }

    private void SetupFadeCanvas()
    {
        if (Instance == null)
        {

        }
        else
        {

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

    private void SetMockGameManagerAndUserData()
    {

        // gameManager = gameObject.AddComponent<GameManager>();
        Debug.Log("LIHAT 11");
        Instance.currentSelectedSlotGame = 2;
        List<string> secondGameData = new() { "ㅏ", "ㅓ", "ㅗ", "ㅜ", "ㅡ", "ㅣ", "ㅇ", "ㄱ", "ㄴ", "ㄷ", "ㄹ", "아", "어", "이", "오", "우", "으", "가", "거", "기", "고", "구", "그", "나", "너", "니", "노", "누", "느", "다", "더", "디", "도", "두", "드", "라", "러", "리", "로", "루", "르", "아이", "오이", "아가", "가구", "구두", "고기", "나", "나이", "나라", "다리", "라디오", "거리" };
        List<string> thirdGameData = new() { "ㅑ", "ㅕ", "ㅛ", "ㅠ", "ㅁ", "ㅂ", "ㅅ", "ㅈ", "ㅎ", "먀", "며", "묘", "뮤", "뱌", "벼", "뵤", "뷰", "샤", "셔", "쇼", "슈", "쟈", "져", "죠", "쥬", "햐", "혀", "효", "휴", "나라", "가구", "나무", "모자", "다리미", "바나나", "버스", "바지", "사자", "서류", "시소", "여자", "휴지", "주스" };
        List<string> fourthGameData = new() { "ㅐ", "ㅒ", "ㅔ", "ㅖ", "ㅘ", "ㅙ", "ㅚ", "ㅝ", "ㅞ", "ㅟ", "ㅢ", "무지개", "베개", "얘기", "시계", "사과", "화가", "돼지", "교회", "더워요", "스웨터", "가위", "의자" };
        List<string> fiveGameData = new() { "ㅊ", "ㅋ", "ㅌ", "ㅍ", "ㄲ", "ㄸ", "ㅃ", "ㅆ", "ㅉ", "티셔츠", "카메라", "토마토", "아파트", "포도", "토끼", "코끼리", "메뚜기", "뿌리", "아빠", "쓰레기", "찌개 " };
        List<string> sixGameData = new() { "ㅊ", "ㅋ", "ㅌ", "ㅍ", "ㄲ", "ㄸ", "ㅃ", "ㅆ", "ㅉ", "bang", "gom", "수박", "부엌", "밖", "눈", "산", "숟가락", "옷", "있다", "낮", "꽃", "밭", "하얗다", "달", "말", "삼", "곰", "밥", "잎", "방", "공" };
        List<string> totalAll = new(secondGameData);
        totalAll.AddRange(thirdGameData);
        totalAll.AddRange(fourthGameData);
        totalAll.AddRange(fiveGameData);
        totalAll.AddRange(sixGameData);
        Instance.SaveUserGameData("Master", 13, 0, new List<string> { }, true);
        // gameManager.SaveUserGameData("test", 1, 0, new List<string> { "ㅑ", "ㅕ", "ㅛ", "ㅠ", "ㅁ", "ㅂ", "ㅅ", "ㅈ", "ㅎ" }, true);
    }

    public void SwitchPosition(Transform transform, Action onComplete)
    {
        fadeCanvasGameObject.SetActive(true);

        fadeCanvasCanvasGroup.DOFade(1, 2).SetEase(Ease.OutQuint).OnComplete(() =>
               {
                   PersistentXRManager.Instance.RepositionXROrigin(transform);
                   onComplete.Invoke();
               });
        fadeCanvasCanvasGroup.DOFade(0, 2).SetEase(Ease.OutQuint).SetDelay(2).OnComplete(() =>
        {

            fadeCanvasGameObject.SetActive(false);
        });


    }

    // Switch to a new scene (unloads current scene)
    // Modified SwitchScene method to include player positioning
    public void SwitchSceneToPosition(string sceneName, string spawnPointName, bool withoutFadeIn = false, int delayToFadeOut = 2)
    {
        currentSceneName = GetDisplaySceneName(sceneName);

        if (!withoutFadeIn)
        {
            fadeCanvasGameObject.SetActive(true);

            // Create a sequence to chain the animations properly


            fadeCanvasCanvasGroup.DOFade(1, 1).SetEase(Ease.OutQuint).OnComplete(() =>
               {
                   StartCoroutine(SwitchSceneToPositionAsync(sceneName, spawnPointName));
               });
            fadeCanvasCanvasGroup.DOFade(0, 2).SetEase(Ease.OutQuint).SetDelay(delayToFadeOut).OnComplete(() =>
            {

                fadeCanvasGameObject.SetActive(false);
            });




        }
        else
        {
            StartCoroutine(SwitchSceneToPositionAsync(sceneName, spawnPointName));

            fadeCanvasCanvasGroup.DOFade(0, 2).SetEase(Ease.OutQuint).SetDelay(1f).OnComplete(() =>
            {
                fadeCanvasGameObject.SetActive(false);
            });
        }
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
        // VRFadeManager.FadeIn(7f);
        // Show loading screen if enabled
        // if (useLoadingScreen)
        // {
        //     // yield return StartCoroutine(LoadSceneAdditiveAsync(loadingSceneName));
        //     yield return null;
        // }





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
            PersistentXRManager.Instance.RepositionXROrigin(spawnPoint.transform);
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
        data.level = PlayerPrefs.GetInt(prefix + "Level", 1);
        data.score = PlayerPrefs.GetInt(prefix + "Score", 0);
        data.hasData = true;

        string placedObjectsJson = PlayerPrefs.GetString(prefix + "PlacedObjects", "");
        if (!string.IsNullOrEmpty(placedObjectsJson))
        {
            var wrapper = JsonUtility.FromJson<Serializable<PlacedObjectData[]>>(placedObjectsJson);
            data.placedObjects = wrapper.target;
        }






        string learnedJson = PlayerPrefs.GetString(prefix + "LearnedCharacters", "");
        if (!string.IsNullOrEmpty(learnedJson))
        {
            var wrapper = JsonUtility.FromJson<Serializable<List<string>>>(learnedJson);
            data.learnedCharacters = wrapper.target;
        }

        if (PlayerPrefs.HasKey(prefix + "PlacedObjects"))
        {

            string dataObjectCustomRoom = PlayerPrefs.GetString(prefix + "PlacedObjects", "");
            PlacedObjectsWrapper dataObjectCustomRoomWrapper = JsonUtility.FromJson<PlacedObjectsWrapper>(dataObjectCustomRoom);
            var dataresult = dataObjectCustomRoomWrapper.placedObjects;

            if (dataresult != null)
            {
                Debug.Log(slot + " User result : " + dataresult.Count());
            }
            else
            {
                Debug.Log(slot + " User result : Null");
            }

        }
        if (currentUserGameData.placedObjects != null)
        {
            Debug.Log(slot + " User PLACED %%%%%%%% : " + currentUserGameData.placedObjects.Count());
        }
        else
        {
            Debug.Log(slot + " User PLACED %%%%%%%% : NULL");
        }


        currentUserGameData = data;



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
        if (data.placedObjects != null)
        {
            string resultPlaced = JsonUtility.ToJson(new Serializable<PlacedObjectData[]>(data.placedObjects));
            PlayerPrefs.SetString(prefix + "PlacedObjects", resultPlaced);
        }



        string learnedJson = JsonUtility.ToJson(new Serializable<List<string>>(data.learnedCharacters));
        PlayerPrefs.SetString(prefix + "LearnedCharacters", learnedJson);
        currentUserGameData = data;
        PlayerPrefs.Save();
        Debug.Log($"Saved to slot {currentSelectedSlotGame}: {playerName} completed level {level} with score {score}");
    }
    public void SaveUserGameData(string playerName, int level, int score, List<string> learnedHanguels, bool isMocked = false)
    {

        UserGameData data = new UserGameData(playerName, level, score, true);

        string prefix = $"Slot{currentSelectedSlotGame}_";
        PlayerPrefs.SetString(prefix + "PlayerName", data.playerName);
        PlayerPrefs.SetString(prefix + "CompletionDate", data.completionDate);
        PlayerPrefs.SetInt(prefix + "Level", data.level);
        PlayerPrefs.SetInt(prefix + "Score", data.score);
        PlayerPrefs.SetInt(prefix + "HasData", 1); // Mark slot as used
        string learnedJson;
        if (isMocked)
        {
            learnedJson = JsonUtility.ToJson(new Serializable<List<string>>(learnedHanguels));

        }
        else
        {
            learnedJson = JsonUtility.ToJson(new Serializable<List<string>>(data.learnedCharacters));

        }


        // if (GetMockData() != null)
        // {
        //     string resultPlaced = JsonUtility.ToJson(new Serializable<PlacedObjectData[]>(GetMockData()));
        //     PlayerPrefs.SetString(prefix + "PlacedObjects", resultPlaced);
        //     if (resultPlaced != null)
        //     {
        //         Debug.Log("Placed Boy" + resultPlaced);
        //         Debug.Log("Placed Boy" + learnedJson);

        //     }
        //     else
        //     {
        //         Debug.Log("No placed");
        //     }
        // }



        PlayerPrefs.SetString(prefix + "LearnedCharacters", learnedJson);
        currentUserGameData = data;
        PlayerPrefs.Save();
        Debug.Log($"Saved to slot {currentSelectedSlotGame}: {playerName} completed level {level} with score {score}");
    }
    public void UpdateLevel(int newLevel)
    {
        if (currentUserGameData != null && newLevel > currentUserGameData.level)
        {

            currentUserGameData.level = newLevel;
            SaveUserGameData(); // Call the parameterless version
        }
    }

    public void AddScore(int score)
    {

        Debug.Log("Add Score 0000");

        if (currentUserGameData != null)
        {
            Debug.Log("Add Score 111");
            currentUserGameData.score += score;
            OnCoinEarned(currentUserGameData.score);
            SaveUserGameData();
        }
    }

    public void ReduceScore(int score)
    {

        Debug.Log("@@@@@@@@ REDUCE : " + score);
        if (currentUserGameData != null)
        {
            Debug.Log("@@@@@@@@ REDUCE 2: " + score);

            currentUserGameData.score -= score;
            OnCoinEarned(currentUserGameData.score);
            SaveUserGameData();
        }
    }

    public void SaveCustomRommData(List<PlacedObjectData> placeableObjectsParams)
    {
        currentUserGameData.placedObjects = placeableObjectsParams.ToArray();
        SaveUserGameData();
    }


    public void CompleteLesson(string hangulCharacter)
    {
        currentUserGameData.MarkCharacterLearned(hangulCharacter);
        SaveUserGameData(); // Your update function
    }
    private void SaveUserGameData()
    {
        if (currentUserGameData == null)
        {
            Debug.LogError("No current game data to save!");
            return;
        }

        string prefix = $"Slot{currentSelectedSlotGame}_";
        PlayerPrefs.SetString(prefix + "PlayerName", currentUserGameData.playerName);
        PlayerPrefs.SetString(prefix + "CompletionDate", currentUserGameData.completionDate);
        PlayerPrefs.SetInt(prefix + "Level", currentUserGameData.level);
        PlayerPrefs.SetInt(prefix + "Score", currentUserGameData.score);
        PlayerPrefs.SetInt(prefix + "HasData", 1);

        if (currentUserGameData.placedObjects != null)
        {
            string resultPlaced = JsonUtility.ToJson(new Serializable<PlacedObjectData[]>(currentUserGameData.placedObjects));
            PlayerPrefs.SetString(prefix + "PlacedObjects", resultPlaced);
        }



        string learnedJson = JsonUtility.ToJson(new Serializable<List<string>>(currentUserGameData.learnedCharacters));
        PlayerPrefs.SetString(prefix + "LearnedCharacters", learnedJson);
        PlayerPrefs.Save();

        if (PlayerPrefs.HasKey(prefix + "PlacedObjects"))
        {

            string dataObjectCustomRoom = PlayerPrefs.GetString(prefix + "PlacedObjects", "");
            PlacedObjectsWrapper dataObjectCustomRoomWrapper = JsonUtility.FromJson<PlacedObjectsWrapper>(dataObjectCustomRoom);
            var dataresult = dataObjectCustomRoomWrapper.placedObjects;

            if (dataresult != null)
            {
                Debug.Log("User result : " + dataresult.Count());
            }
            else
            {
                Debug.Log("User result : Null");
            }

        }
        if (currentUserGameData.placedObjects != null)
        {
            Debug.Log("User PLACED %%%%%%%% : " + currentUserGameData.placedObjects.Count());
        }
        else
        {
            Debug.Log("User PLACED %%%%%%%% : NULL");
        }

        Debug.Log($"Updated slot {currentSelectedSlotGame}: {currentUserGameData.playerName}");
    }



    void InitializeUserGameData()
    {
        SetMockGameManagerAndUserData();
        for (int i = 0; i < MAX_SAVE_SLOTS; i++)
        {
            UserGameData userGameData = LoadUserGameData(i);
            listUserGameData.Add(userGameData);
        }
    }

    public void ReinizializeData()
    {

        listUserGameData.Clear();
        Debug.Log("LIHAT 22");
        for (int i = 0; i < MAX_SAVE_SLOTS; i++)
        {
            UserGameData userGameData = LoadUserGameData(i);
            listUserGameData.Add(userGameData);
        }
    }


    void InitializeHangulData()
    {
        // Create basic vowels (모음)
        hanguelManager = gameObject.AddComponent<HanguelManager>();
        // hanguelManager.LoadHangulData("HangulJsonDatabaseSesi2");
        // CreateBasicVowelData();
        // CreateBasilKonsonanData();
    }

    public static string GetDisplaySceneName(string scene)
    {
        var map = new Dictionary<string, string>
    {
        { "HistoryHangulExplanationScene", "History Scene" },
        { "QuizScene", "Quiz Scene" },
        { "RuangSesi2", "Ruang Sesi 2" },
        { "RuangSesi3", "Ruang Sesi 3" },
        { "RuangSesi4", "Ruang Sesi 4" },
        { "RuangSesi5", "Ruang Sesi 5" },
        { "RuangSesi6", "Ruang Sesi 6" }
    };

        return map.TryGetValue(scene, out var displayName)
            ? displayName
            : scene; // fallback to original if not found
    }

    public PlacedObjectData[] GetMockData()
    {
        PlacedObjectData mockData = new PlacedObjectData();

        // Store object info
        mockData.objectName = "Pot1";

        // Position
        mockData.posX = 2.5f;
        mockData.posY = 0.1f;
        mockData.posZ = -1.2f;

        // Rotation (45 degrees on Y-axis)
        mockData.rotX = 0f;
        mockData.rotY = 0.3826834f;
        mockData.rotZ = 0f;
        mockData.rotW = 0.9238795f;

        // Scale
        mockData.scaleX = 1.0f;
        mockData.scaleY = 1.0f;
        mockData.scaleZ = 1.0f;

        return new PlacedObjectData[] { mockData };
    }



    // void CreateBasilKonsonanData()
    // {
    //     CreateKonsonan_Silent();
    //     CreateKonsonan_GE();
    //     CreateKonsonan_NE();
    //     CreateKonsonan_DE();
    //     CreateKonsonan_RE();
    //     listOfListHangulData.Add(listOfHangulKonsonanData);
    // }







    // void CreateKonsonan_Silent()
    // {

    //     HangulData a = new HangulData(
    //                "ㅇ",
    //                "Resources/Hanguel/Sounds/o.wav",
    //                "Resources/Hanguel/Images/o.png",
    //                5);
    //     List<Stroke> listStroke = new List<Stroke>(){
    //      new Stroke()
    //     {

    //         drawDuration = 2f,
    //         drawDelay = .3f,
    //         isCircle = true,
    //         circleData = new CircleData(){
    //             center = new Vector3(0,1, 3.2f),
    //             radiusX = 0.29f,
    //             radiusY = 0.28f,
    //             startAngle = 0f,
    //             endAngle = 360f,
    //             segments = 36,
    //         }
    //     }
    //     };
    //     a.strokes = listStroke;
    //     listOfHangulKonsonanData.Add(a);
    // }

    // void CreateKonsonan_GE()
    // {

    //     HangulData a = new HangulData(
    //                "ㄱ",
    //                "Resources/Hanguel/Sounds/ge.wav",
    //                "Resources/Hanguel/Images/o.png",
    //                5);
    //     List<Stroke> listStroke = new List<Stroke>(){
    //     new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(-0.285f, 1.3f, 3.2f), new Vector3(0.285f, 1.3f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = .3f,
    //         isCircle = false
    //     },
    //     new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(0.285f, 1.3f, 3.2f), new Vector3(0.285f, 0.85f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = 0f,
    //         isCircle = false,
    //     }
    //    };
    //     a.strokes = listStroke;
    //     listOfHangulKonsonanData.Add(a);
    // }

    // void CreateKonsonan_NE()
    // {

    //     HangulData a = new HangulData(
    //                "ㄴ",
    //                "Resources/Hanguel/Sounds/o.wav",
    //                "Resources/Hanguel/Images/o.png",
    //                5);
    //     List<Stroke> listStroke = new List<Stroke>(){
    //     new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(-0.285f, 1.3f, 3.2f), new Vector3(-0.285f, 0.85f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = .3f,
    //         isCircle = false
    //     },
    //     new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(-0.285f, 0.85f, 3.2f), new Vector3(0.285f, 0.85f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = 0f,
    //         isCircle = false,
    //     }
    //    };
    //     a.strokes = listStroke;
    //     listOfHangulKonsonanData.Add(a);
    // }

    // void CreateKonsonan_DE()
    // {

    //     HangulData a = new HangulData(
    //                "ㄷ",
    //                "Resources/Hanguel/Sounds/o.wav",
    //                "Resources/Hanguel/Images/o.png",
    //                5);
    //     List<Stroke> listStroke = new List<Stroke>(){
    //         new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(-0.285f, 1.3f, 3.2f), new Vector3(0.285f, 1.3f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = .3f,
    //         isCircle = false
    //     },
    //     new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(-0.285f, 1.3f, 3.2f), new Vector3(-0.285f, 0.85f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = .2f,
    //         isCircle = false
    //     },
    //     new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(-0.285f, 0.85f, 3.2f), new Vector3(0.285f, 0.85f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = 0f,
    //         isCircle = false,
    //     }
    //    };
    //     a.strokes = listStroke;
    //     listOfHangulKonsonanData.Add(a);
    // }

    // void CreateKonsonan_RE()
    // {

    //     HangulData a = new HangulData(
    //                "ㄹ",
    //                "Resources/Hanguel/Sounds/o.wav",
    //                "Resources/Hanguel/Images/o.png",
    //                5);
    //     List<Stroke> listStroke = new List<Stroke>(){
    //        new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(-0.285f, 1.3f, 3.2f), new Vector3(0.285f, 1.3f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = .3f,
    //         isCircle = false
    //     },
    //     new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(0.285f, 1.3f, 3.2f), new Vector3(0.285f, 1.075f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = 0f,
    //         isCircle = false,
    //     },
    //         new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(-0.285f, 1.075f, 3.2f), new Vector3(0.285f, 1.075f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = .2f,
    //         isCircle = false
    //     },
    //     new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(-0.285f, 1.075f, 3.2f), new Vector3(-0.285f, 0.85f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = .2f,
    //         isCircle = false
    //     },
    //     new Stroke()
    //     {
    //         points = new Vector3[] { new Vector3(-0.285f, 0.85f, 3.2f), new Vector3(0.285f, 0.85f, 3.2f) },
    //         drawDuration = 1f,
    //         drawDelay = 0f,
    //         isCircle = false,
    //     }

    //    };
    //     a.strokes = listStroke;
    //     listOfHangulKonsonanData.Add(a);
    // }
}


[System.Serializable]
public class Stroke
{
    public Vector3[] points;
    public float drawDuration;
    public float drawDelay;
    public bool isCircle;
    public bool isCurve; // Add this new field
    public CircleData circleData;
    public CurveData curveData; // Add this new field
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
[System.Serializable]
public class CurveData
{
    public Vector3 startPoint;
    public Vector3 controlPoint1;
    public Vector3 controlPoint2;
    public Vector3 endPoint;
    public int segments = 20; // Resolution of the curve
    public bool isQuadratic = false; // true for quadratic (1 control point), false for cubic (2 control points)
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

    public PlacedObjectData[] placedObjects;

    public List<string> learnedCharacters = new List<string>();

    public bool hasData;

    public UserGameData()
    {
        playerName = "";
        completionDate = "";
        level = 0;
        score = 0;
        hasData = false;
        learnedCharacters = new List<string>();
    }

    public UserGameData(string name, int levelNumber, int playerScore, bool hasDataParam)
    {
        playerName = name;
        level = levelNumber;
        score = playerScore;
        hasData = hasDataParam;
        completionDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm");
        learnedCharacters = new List<string>();
    }

    public bool IsCharacterLearned(string hangulWord)
    {
        return learnedCharacters.Contains(hangulWord);
    }

    // Mark character as learned
    public void MarkCharacterLearned(string hangulWord)
    {
        if (!learnedCharacters.Contains(hangulWord))
        {
            learnedCharacters.Add(hangulWord);
        }
    }
}

[System.Serializable]
public class Serializable<T>
{
    public T target;
    public Serializable(T target) { this.target = target; }
}


public class PlacedObjectsWrapper
{
    public PlacedObjectData[] placedObjects;
}