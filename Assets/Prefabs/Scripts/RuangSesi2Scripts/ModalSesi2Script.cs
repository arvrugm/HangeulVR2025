using System;
using System.Collections;
using System.Collections.Generic;
using BitWave_Labs.AnimatedTextReveal;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModalSesi2Script : MonoBehaviour
{

    [SerializeField] private RectTransform canvasRect;
    // [SerializeField] private RectTransform rightModalRect;

    // [SerializeField] GameObject playButtonsVowel;

    [SerializeField] private CanvasGroup infoModalCanvasGroup;
    private RectTransform infoModalRect;
    [SerializeField] private CanvasGroup rightModalCanvasGroup;
    private RectTransform rightModalRect;
    private TextMeshProUGUI titleRightModal;
    private TextMeshProUGUI subtitleRightModal;
    private Image imageRightModal;
    private Button buttonRightModal;


    [SerializeField] private CanvasGroup nextButtonRightModalCanvasGroup;

    private RectTransform nextButtonRightModalRectTransform;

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
    [SerializeField] private HanguelButtonGenerator hanguelButtonGenerator;
    private List<HangulData> listHangulData = new List<HangulData>();
    private int currentListofListHangulDataIndex = 0;
    private List<Button> listVowelButtons = new List<Button>();
    private GameManager gameManager;



    private HanguelManager hanguelManager;




    private AnimateText textAnimationScript;


    private void SetMockGameManagerAndUserData()
    {
        gameManager = gameObject.AddComponent<GameManager>();
        gameManager.currentSelectedSlotGame = 0;
        gameManager.SaveUserGameData("test", 1, 0);
        gameManager.LoadUserGameData(0);
    }


    void Awake()
    {
        //Mock Data
        // hanguelManager = gameObject.AddComponent<HanguelManager>();

        SetMockGameManagerAndUserData();
        SetupHanguelData();
        SetupRightModal();
        SetupHanguelVowelComponentView();
        SetupInfoModal();
    }

    private void SetupHanguelData()
    {
        hanguelManager = GameManager.Instance.hanguelManager;
        hanguelManager.LoadHangulData("HangulJsonDatabaseSesi2");

    }

    private void SetupRightModal()
    {
        rightModalRect = rightModalCanvasGroup.GetComponent<RectTransform>();
        titleRightModal = rightModalCanvasGroup.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>();
        subtitleRightModal = rightModalCanvasGroup.transform.GetChild(0).GetChild(1).GetComponent<TextMeshProUGUI>();
        imageRightModal = rightModalCanvasGroup.transform.GetChild(0).GetChild(2).GetComponent<Image>();

        nextButtonRightModalRectTransform = nextButtonRightModalCanvasGroup.GetComponent<RectTransform>();
        buttonRightModal = nextButtonRightModalCanvasGroup.GetComponentInChildren<Button>();

        buttonRightModal.onClick.AddListener(() =>
         {
             NextLesson();
             hanguelButtonGenerator.ClearExistingButtons();
             SetupHanguelKonsonanComponentView();
             currentListofListHangulDataIndex += 1;
         });
    }

    private void SetupRightModalKonsonan()
    {
        titleRightModal.text = "Selamat!!";
        subtitleRightModal.text = "Apakah teman-teman sudah bisa membaca dan tulis lima konsonan Korea yang baru saja kita pelajari? Kalau sudah, mari kita belajar mengombinasikan konsonan dan vokal yang sudah kita pelajari. Silakan pindah ke ruang kombinasi satu";
        imageRightModal.gameObject.SetActive(false);


        buttonRightModal.onClick.AddListener(() =>
         {
         });

    }

    private void SetupHanguelVowelComponentView()
    {
        hanguelButtonGenerator.Setup(audioSource, hangulDrawerWithGuidenceClass);
        listHangulData = hanguelManager.listHangulData.GetRange(0, 6);
        hanguelButtonGenerator.buttonsPerRow = listHangulData.Count;
        hanguelButtonGenerator.spacing = 5f;
        hanguelButtonGenerator.checkAllHanguelsLearned = (isAllLearned) =>
        {
            ShowNextLessonButtonInRightModal();
        };
        hanguelButtonGenerator.GenerateButtons(listHangulData);

    }


    private void SetupHanguelKonsonanComponentView()
    {
        listHangulData = hanguelManager.listHangulData.GetRange(6, 5);
        hanguelButtonGenerator.buttonsPerRow = listHangulData.Count;
        hanguelButtonGenerator.spacing = 5f;
        hanguelButtonGenerator.checkAllHanguelsLearned = (isAllLearned) =>
        {
            ShowNextLessonKombinasiInRightModal();
        };
        hanguelButtonGenerator.GenerateButtons(listHangulData);
        SetupRightModalKonsonan();

    }

    private void SetupInfoModal()
    {
        infoModalRect = infoModalCanvasGroup.GetComponent<RectTransform>();
        infoModalRect.transform.GetChild(0).GetChild(2).GetChild(0).GetComponent<Button>().onClick.AddListener(() =>
        {
            HideInfoModal();
        });
        hanguelButtonGenerator.specialHanguelKonsonanData += ShowInfoModal;
    }

    // private void SetupButtonsVowel()
    // {
    //     listVowelButtons.Clear();
    //     for (int i = 0; i < listHangulData.Count; i++)
    //     {
    //         int optionIndex = i;
    //         playButtonsVowel.transform.GetChild(i).GetChild(0).GetComponent<Button>().onClick.AddListener(() =>
    //         {
    //             if (GameManager.Instance.currentUserGameData.IsCharacterLearned(listHangulData[optionIndex].hangulWord))
    //             {
    //                 OnPlayCharacter(optionIndex, false);
    //             }
    //             else
    //             {
    //                 OnPlayCharacter(optionIndex, true);
    //             }
    //         });
    //         listVowelButtons.Add(playButtonsVowel.transform.GetChild(i).GetChild(0).GetComponent<Button>());
    //     }
    // }

    // public void OnPlayCharacter(int index, bool isPlayedCollectPoint = true)
    // {
    //     Debug.Log("Sound Path: " + listHangulData[index].soundPath);

    //     PlaySoundFromPath(listHangulData[index].soundPath, () =>
    //     {
    //         hangulDrawerWithGuidenceClass.PlayHanguel(listHangulData[index].strokes, () =>
    //         {
    //             if (isPlayedCollectPoint) PlaySoundFromPath("Resources/Hanguel/Sounds/collectCoinSound.wav");
    //         });
    //         // GameManager.Instance.CompleteLesson(listHangulData[index].hangulWord);
    //         if (currentListofListHangulDataIndex == 0)
    //         {
    //             if (CheckAllVowelsLearned())
    //             {
    //                 NextLesson();
    //                 listHangulData = GameManager.Instance.listOfListHangulData[currentListofListHangulDataIndex];
    //             }
    //         }
    //     });
    // }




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
                hanguelButtonGenerator.OnShowGameObject();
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
               hanguelButtonGenerator.OnShowGameObject();
               textAnimationScript.OnNextAnimation();
               //    hangulKonsonanCharacters.gameObject.SetActive(true);
               //    hangulKonsonanCharacters.alpha = 0f;
               //    hangulKonsonanCharacters.DOFade(1.5f, 1f).SetEase(Ease.InQuint);

               //    gameObjectsPlayKonsonanButtons.SetActive(true);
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
        Vector3 initialPositionRightModal = new Vector3(2.5f, 3.11f, 3.46f);

        titleTMP.gameObject.SetActive(false);
        subtitleTMP.gameObject.SetActive(false);
        rightModalCanvasGroup.gameObject.SetActive(false);

        titleTMP.text = "Selamat";
        titleTMP.rectTransform.anchoredPosition = endPositionTitle;
        subtitleTMP.rectTransform.anchoredPosition = endPositionSubtitle;
        subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
        subtitleTMP.alignment = TextAlignmentOptions.Center;
        modalButton.anchoredPosition = endPositionButton;
        rightModalRect.anchoredPosition = initialPositionRightModal;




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

    private void ShowNextLessonButtonInRightModal()
    {
        nextButtonRightModalCanvasGroup.alpha = 0;
        nextButtonRightModalRectTransform.localScale = Vector3.zero;
        nextButtonRightModalCanvasGroup.gameObject.SetActive(true);
        nextButtonRightModalCanvasGroup.DOFade(1, 1).SetEase(Ease.OutQuint);
        nextButtonRightModalRectTransform.DOScale(new Vector3(0.3936928f, 0.3936928f, 0.3936928f), 1f).SetEase(Ease.OutQuint);

    }

    private void ShowNextLessonKombinasiInRightModal()
    {
        rightModalCanvasGroup.gameObject.SetActive(true);
        Vector3 endPositionRightModal = new(3.89f, 2.99f, 2.97f);
        rightModalRect.DOAnchorPos3D(endPositionRightModal, 1.6f).SetEase(Ease.OutQuint);
    }

    private void ShowInfoModal()
    {
        infoModalCanvasGroup.alpha = 0;
        infoModalRect.localScale = Vector3.zero;
        infoModalCanvasGroup.gameObject.SetActive(true);
        infoModalCanvasGroup.DOFade(1, 1).SetEase(Ease.OutQuint);
        infoModalRect.DOScale(new Vector3(0.01966f, 0.01966f, 0.01966f), 1f).SetEase(Ease.OutQuint);
    }

    private void HideInfoModal()
    {
        infoModalCanvasGroup.DOFade(0, 1).SetEase(Ease.OutQuint);
        infoModalRect.DOScale(Vector3.zero, 1).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            infoModalCanvasGroup.gameObject.SetActive(false);
        });
    }


}
