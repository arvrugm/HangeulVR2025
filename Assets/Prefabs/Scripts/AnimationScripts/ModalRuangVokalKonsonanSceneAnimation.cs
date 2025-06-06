
using System;
using System.Collections;
using System.Collections.Generic;
using BitWave_Labs.AnimatedTextReveal;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ModalRuangVokalKonsonanSceneAnimation : MonoBehaviour
{
    [SerializeField] private RectTransform canvasRect;
    // [SerializeField] private RectTransform rightModalRect;

    [SerializeField] private CanvasGroup rightModalCanvasGroup;
    private RectTransform rightModalRect;

    // [SerializeField] private RectTransform titleRect;
    [SerializeField] private TextMeshProUGUI titleTMP;

    [SerializeField] private TextMeshProUGUI subtitleTMP;
    [SerializeField] private TextMeshProUGUI tmpTextButton;
    [SerializeField] private RectTransform modalButton;

    [SerializeField] private Image backgroundModalButton;
    [SerializeField] private GameObject gameObjectsPlayVowelButtons;
    [SerializeField] private GameObject gameObjectsPlayKonsonanButtons;

    [SerializeField] private Image checkIconImage;


    [SerializeField] private GameObject textAnimationObject;
    [SerializeField] private TextMeshProUGUI hangulVowelCharacters;

    [SerializeField] private TextMeshProUGUI hangulKonsonanCharacters;

    [SerializeField] private HangulDrawerWithGuidence hangulDrawerWithGuidenceClass;
    [SerializeField] private AudioSource audioSource;
    private List<HangulData> listHangulData;
    private int currentListofListHangulDataIndex = 0;



    private AnimateText textAnimationScript;
    private HanguelManager hanguelManager;






    void Awake()
    {
        hanguelManager = gameObject.AddComponent<HanguelManager>();
        hanguelManager.LoadHangulData("HangulJsonDatabaseSesi2");
    }

    void Start()
    {
        listHangulData = hanguelManager.listHangulData.GetRange(0, 5);
        rightModalRect = rightModalCanvasGroup.GetComponent<RectTransform>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnPlayCharacter(int index)
    {
        Debug.Log("Sound Path: " + listHangulData[index].soundPath);
        PlaySoundFromPath(listHangulData[index].soundPath, () =>
        {
            hangulDrawerWithGuidenceClass.PlayHanguel(listHangulData[index].strokes);
            listHangulData[index].MarkAsLearned();
            if (currentListofListHangulDataIndex == 0)
            {
                if (CheckAllVowelsLearned())
                {
                    NextLesson();
                    // listHangulData = GameManager.Instance.listOfListHangulData[currentListofListHangulDataIndex];
                }
            }
        });
    }

    private void PlaySoundFromPath(string soundPath, Action onComplete = null)
    {
        StartCoroutine(LoadAndPlaySound(soundPath, onComplete));
    }

    private IEnumerator LoadAndPlaySound(string soundPath, Action onComplete)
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


    public void OnStartCourse()
    {

        if (currentListofListHangulDataIndex == 0)
        {
            Vector2 endSizeCanvas = new(300, 150); // 150, 100
            Vector2 endPositionCanvas = new(0, 56); // 0, 2
            Vector2 endPositionTitle = new(0, 25); // 0,0
            Vector2 endPositionSubtitle = new(0, 26); // 0,5
            Vector2 endSizeSubtitle = new(295, 50); // 170, 50
            Vector3 endPositionRightModal = new(3.89f, 2.99f, 2.97f);

            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 2f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 2f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
                textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
                textAnimationScript.OnNextAnimation();
                hangulVowelCharacters.gameObject.SetActive(true);
                hangulVowelCharacters.alpha = 0f;
                hangulVowelCharacters.DOFade(1.5f, 1f).SetEase(Ease.InQuint);

                gameObjectsPlayVowelButtons.SetActive(true);
                rightModalCanvasGroup.gameObject.SetActive(true);
                rightModalCanvasGroup.alpha = 0f;

                rightModalRect.DOAnchorPos3D(endPositionRightModal, 2f).SetEase(Ease.OutQuint);
                rightModalCanvasGroup.DOFade(1f, 2).SetEase(Ease.InSine);

            });

            Color targetColor = tmpTextButton.color;
            backgroundModalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButton.gameObject.SetActive(false);
                });
        }
        else
        {
            Vector2 endSizeCanvas = new(300, 150); // 200, 125
            Vector2 endPositionTitle = new(26, 25); // 26, 8
            Vector2 endPositionSubtitle = new(0, 28); // 0, 31
            Vector2 endSizeSubtitle = new(295, 50); // 200, 50
                                                    // Vector2 endPositionButton = new(72.4f, -40); // 51.4f, -35 
            checkIconImage.gameObject.SetActive(false);

            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
           {
               titleTMP.text = "Konsonan";
               subtitleTMP.alignment = TextAlignmentOptions.TopLeft;
               titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 2f).SetEase(Ease.OutQuint);
               subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 2f).SetEase(Ease.OutQuint);
               subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
               textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
               textAnimationScript.OnNextAnimation();
               hangulKonsonanCharacters.gameObject.SetActive(true);
               hangulKonsonanCharacters.alpha = 0f;
               hangulKonsonanCharacters.DOFade(1.5f, 1f).SetEase(Ease.InQuint);

               gameObjectsPlayKonsonanButtons.SetActive(true);
           });

            Color targetColor = tmpTextButton.color;
            backgroundModalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButton.gameObject.SetActive(false);
                });
        }

    }


    private void NextLesson()
    {
        Vector2 endSizeCanvas = new(200, 125); // 300, 150
        Vector2 endPositionTitle = new(26, 8); // 0,25
        Vector2 endPositionSubtitle = new(0, 31); // 0, 26
        Vector2 endSizeSubtitle = new(200, 50); // 295, 50
        Vector2 endPositionButton = new(72.4f, -40); // 51.4f, -35 

        titleTMP.gameObject.SetActive(false);
        subtitleTMP.gameObject.SetActive(false);
        rightModalRect.gameObject.SetActive(false);

        hangulVowelCharacters.gameObject.SetActive(false);
        gameObjectsPlayVowelButtons.SetActive(false);
        titleTMP.text = "Selamat";
        titleTMP.rectTransform.anchoredPosition = endPositionTitle;
        subtitleTMP.rectTransform.anchoredPosition = endPositionSubtitle;
        subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
        subtitleTMP.alignment = TextAlignmentOptions.Center;
        modalButton.anchoredPosition = endPositionButton;



        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
       {
           checkIconImage.gameObject.SetActive(true);
           checkIconImage.rectTransform.sizeDelta = new(0, 0);
           checkIconImage.rectTransform.DOSizeDelta(new Vector2(73, 73), 1f).SetEase(Ease.OutQuint);
           backgroundModalButton.DOFade(1f, 1f).SetEase(Ease.OutQuint);
           Color targetColor = tmpTextButton.color;
           tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 1f), 1f);
           modalButton.gameObject.SetActive(true);
           titleTMP.gameObject.SetActive(true);
           titleTMP.alpha = 0f;
           titleTMP.DOFade(1f, .4f).SetEase(Ease.InQuint);
           subtitleTMP.rectTransform.gameObject.SetActive(true);
           textAnimationScript.OnNextAnimation();

       });
    }

    private bool CheckAllVowelsLearned()
    {
        foreach (var hangulData in listHangulData)
        {
            if (!hangulData.isLearned)
            {
                // Found at least one unlearned character
                return false;
            }
        }
        currentListofListHangulDataIndex = 1;


        // If we get here, all are learned
        return true;
    }
}
