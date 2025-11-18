using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System;
using Google.Api;

public class KosakataGenerator : MonoBehaviour
{
    [Header("Prefab Settings")]
    [SerializeField] private SimpleBackgroundMusic simpleBackgroundMusic;
    public GameObject kosakataHangulPrefab; // Assign your prefab in inspector
    public Transform parentContainer; // Container to hold generated prefabs

    [Header("Layout Settings")]
    public int buttonsPerRow = 3;
    public Vector2 spacing = new Vector2(0, 0);
    public Vector2 cellSize = new Vector2(40, 40);

    // private List<CanvasGroup> kosakataImagesCanvasGroup = new List<CanvasGroup>();
    // private List<TextMeshProUGUI> indonesiaTranslationsOfImages = new List<TextMeshProUGUI>();

    [Header("Data")]
    private List<HangulData> listHangulData = new List<HangulData>();
    private CanvasGroup parentContainerCanvasGroup;
    public Action<bool> checkAllHanguelsLearned;


    private RectTransform parentContainerRectTransform;
    private int learnedCount = 0;

    private bool isRecordingNow = false;
    private bool isFinishProcessingAll = true;
    private bool isPlayingSound = false;
    private bool isSendingData = false;
    private int? playingIndex = null;



    private AudioSource audioSource;
    private HangulDrawerWithGuidence hangulDrawerWithGuidenceClass;
    private VoiceQuestionRecognition voiceQuestionRecognition;
    private VoiceRecorderKoreanSpeech voiceRecorderKoreanSpeech;

    private bool isPartialDataKosakata = false;

    private Dictionary<string, int> hanguelSpeechCounter = new Dictionary<string, int>();




    public void Setup(AudioSource audioSourceParam, HangulDrawerWithGuidence hangulDrawerWithGuidenceClassParam)
    {
        audioSource = audioSourceParam;
        hangulDrawerWithGuidenceClass = hangulDrawerWithGuidenceClassParam;
        SetupVoiceRecognition();

        // Example usage
        // GenerateHangulPrefabs();
    }
    private void SetupVoiceRecognition()
    {
        GameObject voiceRecognitionGameObject = GameObject.Find("VoiceRecognition");

        voiceRecorderKoreanSpeech = voiceRecognitionGameObject.GetComponent<VoiceRecorderKoreanSpeech>();
    }



    public void GenerateHangulPrefabs(List<HangulData> listHangulDataParams, List<string> indonesianTranslations)
    {
        listHangulData = listHangulDataParams;
        Debug.Log("List Hangeul Data Number: " + listHangulData.Count);
        hanguelSpeechCounter.Clear();


        // Clear existing children
        ClearContainer();

        // Setup layout first
        SetupLayout();

        // Generate prefabs for each HangulData
        for (int i = 0; i < listHangulData.Count; i++)
        {
            hanguelSpeechCounter.Add(listHangulData[i].hangulWord, 0);
            CreateKosakataHangulPrefab(listHangulData[i], indonesianTranslations[i], i);
        }
    }

    private void SetupLayout()
    {

        // Add Grid Layout Group if not exists
        GridLayoutGroup gridLayout = parentContainer.GetComponent<GridLayoutGroup>();
        if (gridLayout == null)
        {
            gridLayout = parentContainer.gameObject.AddComponent<GridLayoutGroup>();
        }

        gridLayout.cellSize = cellSize;
        gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayout.constraintCount = buttonsPerRow;
        gridLayout.spacing = spacing;
        gridLayout.childAlignment = TextAnchor.MiddleCenter;

        parentContainer.gameObject.SetActive(false);
        parentContainerRectTransform = parentContainer.GetComponent<RectTransform>();
        parentContainerCanvasGroup = parentContainer.GetComponent<CanvasGroup>();
        parentContainerRectTransform.localScale = Vector3.zero;
        parentContainerCanvasGroup.alpha = 0;

    }

    private void CreateKosakataHangulPrefab(HangulData hangulData, string indonesiaTranslation, int i)
    {
        int index = i;
        // Instantiate prefab
        GameObject kosakataGameObject = Instantiate(kosakataHangulPrefab, parentContainer);


        // Get components from prefab (assuming they exist)
        Image kosakataImage = kosakataGameObject.transform.GetChild(0).GetComponent<Image>();
        TextMeshProUGUI hangulText = kosakataGameObject.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI indoText = kosakataGameObject.transform.GetChild(2).GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI recordingText = kosakataGameObject.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>();

        CanvasGroup kosakataImageCanvasGroup = kosakataGameObject.transform.GetChild(0).GetComponent<CanvasGroup>();
        if (GameManager.Instance.currentUserGameData.IsCharacterLearned(hangulData.hangulWord))
        {
            learnedCount++;
            Debug.Log("Learned Count " + learnedCount);
            Debug.Log("List Data Count " + listHangulData.Count);

            if (learnedCount >= listHangulData.Count)
            {
                Debug.Log("Invoke Kosakata");
                checkAllHanguelsLearned?.Invoke(true);
                Debug.Log("Invoke Kosakata 2");

            }
            kosakataImageCanvasGroup.alpha = 1f;
            indoText.text = indonesiaTranslation;
        }
        else
        {
            kosakataImageCanvasGroup.alpha = 0.5f;

        }
        // kosakataImagesCanvasGroup.Add(kosakataImageCanvasGroup);
        // indonesiaTranslationsOfImages.Add(indoText);



        // Alternative if using regular Text component instead of TextMeshPro
        // Text hangulText = newHangul.GetComponentInChildren<Text>();

        // Set data from HangulData
        if (kosakataImage != null && hangulData.imagePath != null)
        {
            kosakataImage.sprite = Resources.Load<Sprite>(hangulData.imagePath);
        }

        if (hangulText != null)
        {
            hangulText.text = hangulData.hangulWord;
        }

        // indoText.gameObject.SetActive(false);

        // Optional: Set name for easier debugging


        // Optional: Add click functionality
        Button button = kosakataGameObject.transform.GetChild(0).GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(() =>
            {
                if (playingIndex == null || playingIndex == index)
                {
                    playingIndex = index;
                    OnHangulClicked(hangulData, kosakataImageCanvasGroup, indoText, recordingText, indonesiaTranslation);
                }
            });
        }
    }

    public void OnShowGameObject()
    {
        parentContainerCanvasGroup.alpha = 0;
        parentContainerRectTransform.localScale = Vector3.zero;
        parentContainerRectTransform.gameObject.SetActive(true);
        parentContainerCanvasGroup.DOFade(1, 1).SetEase(Ease.OutQuint);
        parentContainerRectTransform.DOScale(new Vector3(1, 1, 1), 1f).SetEase(Ease.OutQuint);
    }

    public void OnHideGameObject()
    {
        parentContainerCanvasGroup.DOFade(0, 0.7f).SetEase(Ease.OutQuint);
        parentContainerRectTransform.DOScale(new Vector3(0, 0, 0), 0.7f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            parentContainerRectTransform.gameObject.SetActive(false);

        });
    }

    void PlayHangulSound(string soundPath, Action onComplete = null)
    {
        PlaySoundHanguel.Instance.PlaySoundFromPath(soundPath, audioSource, onComplete);

    }



    private async void OnHangulClicked(HangulData hangulData, CanvasGroup kosakataImageCanvasGroupParam, TextMeshProUGUI indoTextParam, TextMeshProUGUI recordingText, string indonesiaTranslationParam)
    {
        Debug.Log(isPlayingSound + " " + isSendingData + " " + isFinishProcessingAll + " " + isRecordingNow);
        if (isPlayingSound)
        {
            return;
        }
        if (isSendingData)
        {
            return;
        }
        if (!isFinishProcessingAll)
        {
            return;
        }
        if (!isRecordingNow)
        {

            isPlayingSound = true;
            PlayHangulSound(hangulData.soundPath, onComplete: async () =>
            {
                isPlayingSound = false;
                simpleBackgroundMusic.StopSound();
                // voiceQuestionRecognition.OnStartRecord();
                await voiceRecorderKoreanSpeech.OnRecordButtonClick(keyAnswer: hangulData.hangulWord, threshold: 0.7f);
                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/Sounds/recordSound", audioSource);
                isRecordingNow = true;
                if (!GameManager.Instance.currentUserGameData.IsCharacterLearned(hangulData.hangulWord))
                {
                    kosakataImageCanvasGroupParam.alpha = 0.35f;

                }

                recordingText.text = "■";
                recordingText.color = Color.red;
                recordingText.gameObject.SetActive(true);

            });
        }
        else
        {
            simpleBackgroundMusic.PlayTwoSounds("BackgroundSounds/bird", "BackgroundSounds/wind");

            isSendingData = true;
            recordingText.gameObject.SetActive(true);
            recordingText.text = "O";
            recordingText.color = Color.black; // Start transparent
            // bool isCorrectResult = await voiceQuestionRecognition.OnStopRecord(keyAnswer: hangulData.hangulWord, similarityThreshold: 0.75f);
            var (isCorrectResult, similarityScore) = await voiceRecorderKoreanSpeech.OnRecordButtonClick(keyAnswer: hangulData.hangulWord, threshold: 0.7f);
            // isCorrectResult = false;
            isSendingData = false;
            isFinishProcessingAll = false;

            if (hanguelSpeechCounter[hangulData.hangulWord] == 2 && similarityScore > 0.4)
            {
                isCorrectResult = true;
            }
            if (isCorrectResult != null && isCorrectResult == true)
            {
                recordingText.text = "✓";
                recordingText.color = new Color(0, 1, 0, 0); // Start transparent
                recordingText.gameObject.SetActive(true);
                recordingText.DOColor(Color.green, 1f);
                recordingText.DOColor(new Color(0, 1, 0, 0), 0.5f).SetDelay(3f).OnComplete(() =>
                  {
                      recordingText.gameObject.SetActive(false);
                  });

                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/Sounds/correctSound", audioSource, onComplete: () =>
                {
                    if (GameManager.Instance.currentUserGameData.IsCharacterLearned(hangulData.hangulWord))
                    {
                        StartDrawing(hangulData, null, null, null, false, () =>
                        {
                            GameManager.Instance.AddScore(hangulData.coinBonus);
                            isFinishProcessingAll = true;

                        });
                    }
                    else
                    {
                        StartDrawing(hangulData, kosakataImageCanvasGroupParam, indoTextParam, indonesiaTranslationParam, true, () =>
                        {
                            GameManager.Instance.AddScore(hangulData.coinBonus);

                            isFinishProcessingAll = true;

                        });
                    }
                });

            }
            else
            {

                IncrementWordUsage(hangulData.hangulWord, similarityScore);
                recordingText.text = "x";
                recordingText.color = new Color(0, 1, 0, 0); // Start transparent
                recordingText.gameObject.SetActive(true);
                recordingText.DOColor(Color.red, 1f);
                recordingText.DOColor(new Color(0, 1, 0, 0), 0.5f).SetDelay(1.8f).OnComplete(() =>
                  {
                      isFinishProcessingAll = true;
                      recordingText.gameObject.SetActive(false);
                  });
                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/Sounds/wrongSound", audioSource);
                playingIndex = null;
            }
            if (!GameManager.Instance.currentUserGameData.IsCharacterLearned(hangulData.hangulWord))
            {
                kosakataImageCanvasGroupParam.alpha = 0.5f;

            }
            isRecordingNow = false;


        }



    }
    void StartDrawing(HangulData data, CanvasGroup kosakataImageCanvasGroupParam = null, TextMeshProUGUI indoTextParam = null, string indonesiaTranslationParam = null, bool isPlayedCollectPoint = true, System.Action onComplete = null)
    {
        hangulDrawerWithGuidenceClass.PlayHanguel(data.strokes, () =>
          {

              if (isPlayedCollectPoint)
              {
                  learnedCount++;

                  // Check if all complete
                  if (learnedCount >= listHangulData.Count)
                  {
                      checkAllHanguelsLearned?.Invoke(true);
                  }
                  PlaySoundHanguel.Instance.PlaySoundFromPath("Resources/Hanguel/Sounds/collectCoinSound.wav", audioSource, () =>
                  {
                      onComplete.Invoke();
                  });
                  GameManager.Instance.CompleteLesson(data.hangulWord);
                  kosakataImageCanvasGroupParam.alpha = 1f;
                  indoTextParam.text = indonesiaTranslationParam;

              }
              onComplete.Invoke();

              playingIndex = null;

          });


    }

    public void ClearContainer()
    {
        hangulDrawerWithGuidenceClass.ClearAllStrokes();

        // Remove all existing children
        for (int i = parentContainer.childCount - 1; i >= 0; i--)
        {
            if (Application.isPlaying)
            {
                Destroy(parentContainer.GetChild(i).gameObject);
            }
            else
            {
                DestroyImmediate(parentContainer.GetChild(i).gameObject);
            }
        }
    }

    public void IncrementWordUsage(string recognizedWord, float similarityScore)
    {
        if (hanguelSpeechCounter.ContainsKey(recognizedWord))
        {
            if (similarityScore > 0.4)
            {
                hanguelSpeechCounter[recognizedWord]++;
            }
        }

    }

}
