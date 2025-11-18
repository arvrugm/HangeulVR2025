using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BitWave_Labs.AnimatedTextReveal;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class ModalSesi2Script : MonoBehaviour
{

    private enum RightModalStateButton

    {
        vowel,
        konsonan,
        combination,
        kosakata,
        finishStage
    }
    [SerializeField] Animator animator;
    private CancellationTokenSource animationCancellationToken;

    [SerializeField] private GameObject alertExitToMenuCanvasGameOject;


    private CanvasGroup canvasGroupAlertModal;
    private RectTransform rectTransformAlertModal;
    [SerializeField] private RectTransform closeRectTransform;

    [SerializeField] private CanvasGroup backgroundHangeulCanvasGroup;


    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private RectTransform previousRectTransform;
    // [SerializeField] private RectTransform rightModalRect;

    // [SerializeField] GameObject playButtonsVowel;

    [SerializeField] private CanvasGroup infoModalCanvasGroup;
    [SerializeField] private GameObject drawingQuestionWhiteboardAttachmentGameObject;
    private Image drawingQuestionWhiteboardAttachment;


    private RectTransform infoModalRect;
    [SerializeField] private CanvasGroup rightModalCanvasGroup;
    private RectTransform rightModalRect;
    private TextMeshProUGUI titleRightModal;
    private TextMeshProUGUI subtitleRightModal;
    private Image imageRightModal;
    private Button buttonRightModal;
    private bool isReadyToShowRightModal = false;
    private bool isAllKonsonanLearned = false;
    [SerializeField] private Transform spawnPoint;

    [SerializeField] private CanvasGroup leftModalCanvasGroup;
    private RectTransform leftModalRectTransform;

    private RightModalStateButton rightModalStateButton = RightModalStateButton.vowel;



    [SerializeField] private CanvasGroup nextButtonRightModalCanvasGroup;

    private RectTransform nextButtonRightModalRectTransform;

    // [SerializeField] private RectTransform titleRect;
    [SerializeField] private TextMeshProUGUI titleTMP;

    [SerializeField] private TextMeshProUGUI subtitleTMP;
    [SerializeField] private TextMeshProUGUI tmpTextButton;
    [SerializeField] private RectTransform modalButtonRectTransform;
    private Button modalButton;
    private RectTransform buttonRectTransform;
    private TextMeshProUGUI buttonTextMainModal;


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
    private RectTransform hanguelButtonGeneratorRectTransform;
    [SerializeField] private CanvasGroup canvasGroupKV;
    private RectTransform rectTransformKV;
    [SerializeField] private KosakataGenerator kosakataGenerator;
    private RectTransform kosakataGeneratorRectTransform;

    private List<HangulData> listHangulData = new List<HangulData>();
    private int currentListofListHangulDataIndex = 0;

    private List<Button> listVowelButtons = new List<Button>();
    private GameManager gameManager;

    // public GameObject fadeCanvas;
    // public CanvasGroup fadeCanvasGroup;

    private bool isFinishAnimationModal = true;

    private bool isShowButtonRightModalKosakataButton = false;

    Vector2 endPositionTitle = new(0, 0);
    Vector2 endPositionSubtitle = new(0, 0);
    List<string> indonesianTranslationsforKosakata = new List<string>
    {
        "Anak",
        "Mentimun",
        "Bayi",
        "Mebel",
        "Sepatu Kerja",
        "Daging",
        "Aku",
        "Umur",
        "Negara",
        "Jembatan",
        "Radio",
        "Jalan"
    };


    List<string> xParameterPathImages = new List<string>
            {
        "",
        "Hanguel/HanguelImageCombination/a",
        "Hanguel/HanguelImageCombination/eo",
        "Hanguel/HanguelImageCombination/o",
        "Hanguel/HanguelImageCombination/u",
        "Hanguel/HanguelImageCombination/eu",
        "Hanguel/HanguelImageCombination/i",



             };
    List<string> yParameterPathImages = new List<string>
            {

        "Hanguel/HanguelImageCombination/ieung",
        "Hanguel/HanguelImageCombination/ge",
        "Hanguel/HanguelImageCombination/ne",
        "Hanguel/HanguelImageCombination/de",
        "Hanguel/HanguelImageCombination/re"

             };




    private HanguelManager hanguelManager;




    private AnimateText textAnimationScript;


    private void SetMockGameManagerAndUserData()
    {

        // gameManager = gameObject.AddComponent<GameManager>();
        gameManager = GameManager.Instance;
        // gameManager.fadeCanvasGameObject = fadeCanvas;
        // gameManager.fadeCanvasCanvasGroup = fadeCanvasGroup;
        gameManager.currentSelectedSlotGame = 0;
        gameManager.SaveUserGameData("test", 13, 77232, new List<string> { "ㅏ", "ㅓ", "ㅗ", "ㅜ", "ㅡ", "ㅣ", "ㅇ", "ㄱ", "ㄴ", "ㄷ", "ㄹ", "아", "어", "이", "오", "우", "으", "가", "거", "기", "고", "구", "그", "나", "너", "니", "노", "누", "느", "다", "더", "디", "도", "두", "드", "라", "러", "리", "로", "루", "르", }, true);
        // gameManager.SaveUserGameData("test", 13, 77232, new List<string> { "ㅏ", "ㅓ", "ㅗ", "ㅜ", "ㅡ", "ㅣ", "ㅇ", "ㄱ", "ㄴ", "ㄷ", "ㄹ", "아", "어", "이", "오", "우", "으", "가", "거", "기", "고", "구", "그", "나", "너", "니", "노", "누", "느", "다", "더", "디", "도", "두", "드", "라", "러", "리", "로", "루", "르", "아이", "오이", "아가", "가구", "구두", "고기", "나", "나이", "나라", "다리", "라디오", "거리" }, true);
        // gameManager.SaveUserGameData("test", 13, 77232, new List<string> { }, true);
        gameManager.LoadUserGameData(0);
    }


    void Awake()
    {
        //Mock Data
        // hanguelManager = gameObject.AddComponent<HanguelManager>();

        SetMockGameManagerAndUserData();
        SetupHanguelData();
        SetupMainModal();
        SetupRightModal();
        SetupLeftModal();
        SetupHanguelVowelComponentView();
        // SetupHanguelContinuousCombinationComponentView();
        SetupInfoModal();
        SetupDataMainModal();
        SetupAlertExitToMenuGame();
        StartDrawingSetup();

    }




    async void Start()
    {
        await playFirstSound();
        FirstAnimation(time: 4000);
    }

    private void SetupMainModal()
    {
        modalButton = modalButtonRectTransform.transform.GetChild(0).GetComponent<Button>();
        buttonRectTransform = modalButton.GetComponent<RectTransform>();

        buttonTextMainModal = modalButton.GetComponentInChildren<TextMeshProUGUI>();

    }

    private void StartDrawingSetup()
    {
        drawingQuestionWhiteboardAttachment = drawingQuestionWhiteboardAttachmentGameObject.transform.Find("Image")?.GetComponent<Image>();
        hanguelButtonGenerator.imageAttachmentPath = (imagePath) =>
        {
            SetDrawingAttachmentImage(imagePath);
        };
    }

    public void SetDrawingAttachmentImage(string imagePath)
    {
        Color currentColor = drawingQuestionWhiteboardAttachment.color; // Get the current color
        currentColor.a = 0f;                       // Set the alpha component to 0
        drawingQuestionWhiteboardAttachment.color = currentColor;
        drawingQuestionWhiteboardAttachment.sprite = Resources.Load<Sprite>(imagePath);
        drawingQuestionWhiteboardAttachmentGameObject.SetActive(true);
        // drawingQuestionWhiteboardAttachment.rectTransform.sizeDelta = new Vector2(imageDrawingQuizData.imageRelativeWidth, imageDrawingQuizData.imageRelativeHeight);
        currentColor.a = 1f;                       // Set the alpha component to 0
        drawingQuestionWhiteboardAttachment.color = currentColor;
    }




    public async Task playFirstSound()
    {
        await Task.Delay(1000);
        PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/vokalTunggal.mp3", audioSource, () =>
           {
               PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_1.mp3", audioSource);
           });
    }

    private void SetupHanguelData()
    {
        hanguelManager = GameManager.Instance.hanguelManager;
        hanguelManager.LoadHangulData("HangulJsonDatabaseSesi2");
        hanguelButtonGeneratorRectTransform = hanguelButtonGenerator.GetComponent<RectTransform>();

    }


    private void SetupLeftModal()
    {
        leftModalRectTransform = leftModalCanvasGroup.GetComponent<RectTransform>();
        leftModalRectTransform.anchoredPosition3D = new Vector3(-3.4f, 3f, 2.83f);

    }
    private void SetupAlertExitToMenuGame()
    {
        canvasGroupAlertModal = alertExitToMenuCanvasGameOject.GetComponent<CanvasGroup>();
        rectTransformAlertModal = alertExitToMenuCanvasGameOject.GetComponent<RectTransform>();
        alertExitToMenuCanvasGameOject.transform.Find("Background/OkButtonExit").GetComponent<Button>().onClick.AddListener(() =>
        {
            GameManager.Instance.SwitchSceneToPosition("MenuScene", "SpawnPoint");


        });
        alertExitToMenuCanvasGameOject.transform.Find("Background/CancelButtonExit").GetComponent<Button>().onClick.AddListener(() =>
        {
            OnCloseAlertExitModal();
        });
    }

    private void OnCloseAlertExitModal()
    {
        canvasGroupAlertModal.DOFade(0, 0.5f).SetEase(Ease.OutQuint);
        rectTransformAlertModal.DOScale(Vector3.zero, 0.5f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            alertExitToMenuCanvasGameOject.SetActive(false);

        });

    }

    public void ShowAlertExitModal()
    {
        canvasGroupAlertModal.alpha = 0;
        rectTransformAlertModal.localScale = Vector3.zero;
        alertExitToMenuCanvasGameOject.SetActive(true);
        canvasGroupAlertModal.DOFade(1, 1).SetEase(Ease.OutQuint);
        rectTransformAlertModal.DOScale(new Vector3(0.0147F, 0.0147F, 0.0147F), 1f).SetEase(Ease.OutQuint);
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
             if (!isFinishAnimationModal)
             {
                 return;
             }
             switch (rightModalStateButton)
             {
                 case RightModalStateButton.konsonan:
                     HideBackgroundHangeul();
                     NextLessonIntoKonsonan();
                     hanguelButtonGenerator.ClearExistingButtons();
                     SetupHanguelKonsonanComponentView();
                     currentListofListHangulDataIndex += 1;
                     break;
                 case RightModalStateButton.combination:
                     // IMPORTANT: 
                     //  GameManager.Instance.SwitchPosition(spawnPoint, () =>
                     //  {
                     HideBackgroundHangeul();
                     NextLessonIntoCombination();
                     previousRectTransform.gameObject.SetActive(false);
                     HideRightModal();
                     hanguelButtonGenerator.ClearExistingButtons();
                     SetupHanguelContinuousCombinationComponentView();
                     hanguelButtonGenerator.continuousHanguelLearnedInRow = (currentRowShow, isFromFirstShowAnimation, isFinishedCalled) =>
                     {
                         Debug.Log("Current Row Show: " + currentRowShow);
                         switch (currentRowShow)
                         {
                             case 6:
                                 UpdateCanvasRectTransformWithTitleandSubtitle(endSizeCanvas: new Vector2(380, 220), endPositionTitle: new Vector2(-10, 55.3f), endPositionSubtitle: new Vector2(0, 61), onComplete: (() =>
                                 {
                                     hanguelButtonGeneratorRectTransform.anchoredPosition = new Vector2(0, -46.5f); //-26.5
                                     hanguelButtonGeneratorRectTransform.DOAnchorPos(new(0, -26.5f), 1).SetEase(Ease.OutQuint);
                                     isFinishedCalled.Invoke();
                                 }));
                                 break;
                             case 12:
                                 UpdateCanvasRectTransformWithTitleandSubtitle(endSizeCanvas: new Vector2(380, 260), endPositionTitle: new Vector2(-10, 79.3f), endPositionSubtitle: new Vector2(0, 84), onComplete: (() =>
                                 {
                                     hanguelButtonGeneratorRectTransform.anchoredPosition = new Vector2(0, -49); //-29
                                     hanguelButtonGeneratorRectTransform.DOAnchorPos(new(0, -29), 1).SetEase(Ease.OutQuint);
                                     isFinishedCalled.Invoke();
                                 }));
                                 break;
                             case 18:
                                 UpdateCanvasRectTransformWithTitleandSubtitle(endSizeCanvas: new Vector2(380, 300), endPositionTitle: new Vector2(-10, 100.3f), endPositionSubtitle: new Vector2(0, 106), onComplete: (() =>
                                 {
                                     hanguelButtonGeneratorRectTransform.anchoredPosition = new Vector2(0, -51.5f); // -29
                                     hanguelButtonGeneratorRectTransform.DOAnchorPos(new(0, -29), 1).SetEase(Ease.OutQuint);
                                     isFinishedCalled.Invoke();
                                 }));
                                 break;
                             case 24:
                                 UpdateCanvasRectTransformWithTitleandSubtitle(endSizeCanvas: new Vector2(380, 340), endPositionTitle: new Vector2(-10, 122.3f), endPositionSubtitle: new Vector2(0, 129), onComplete: (() =>
                                 {
                                     hanguelButtonGeneratorRectTransform.anchoredPosition = new Vector2(0, -51.5f); // -29
                                     hanguelButtonGeneratorRectTransform.DOAnchorPos(new(0, -29), 1).SetEase(Ease.OutQuint);
                                     isFinishedCalled.Invoke();
                                 }));
                                 break;
                             case 30:
                                 if (isFromFirstShowAnimation)
                                 {
                                     UpdateCanvasRectTransformWithTitleandSubtitle(endSizeCanvas: new Vector2(380, 340), endPositionTitle: new Vector2(-10, 122.3f), endPositionSubtitle: new Vector2(0, 129), onComplete: (() =>
                                   {
                                       hanguelButtonGeneratorRectTransform.anchoredPosition = new Vector2(0, -51.5f); // -29
                                       hanguelButtonGeneratorRectTransform.DOAnchorPos(new(0, -29), 1).SetEase(Ease.OutQuint).OnComplete(() =>
                                       {

                                           isFinishAnimationModal = true;
                                       });
                                       isFinishedCalled.Invoke();
                                   }));
                                 }
                                 Vector3 endPositionRightModal = new(4.44f, 2.94f, 2.78f);
                                 rightModalRect.anchoredPosition3D = endPositionRightModal;
                                 subtitleRightModal.text = "Teman-teman telah menyelesaikan tahap ini dengan baik. Sebagai hadiah, teman-teman telah mendapatkan poin. Tahap berikutnya akan lebih menarik, karena kita akan belajar kosakata yang dapat dikombinasikan dengan lima konsonan dan enam vokal yang sudah kita pelajari. Silakan lanjut ke pembelajaran kosakata satu ";
                                 ShowRightModal();
                                 ShowNextLessonButtonInRightModal("");
                                 rightModalStateButton = RightModalStateButton.kosakata;
                                 break;
                         }
                     };
                     //  });
                     //  NextLessonIntoCombination();
                     //  HideRightModal();
                     //  hanguelButtonGenerator.ClearExistingButtons();
                     currentListofListHangulDataIndex += 1;
                     break;
                 case RightModalStateButton.kosakata:
                     // IMPORTANT: 
                     //  GameManager.Instance.SwitchPosition(spawnPoint, () =>
                     //  {
                     Vector3 endPositionRightModal = new(3.89f, 2.99f, 2.97f);
                     HideRightModal();
                     HideBackgroundHangeul();
                     rightModalRect.anchoredPosition3D = endPositionRightModal;
                     hanguelButtonGenerator.ClearExistingButtons();
                     SetupHanguelKosakataComponentView();
                     NextLessonIntoKosakata();
                     previousRectTransform.gameObject.SetActive(false);

                     //  });
                     currentListofListHangulDataIndex += 1;

                     break;
                 case RightModalStateButton.finishStage:
                     HideBackgroundHangeul();

                     HideRightModal();
                     HideLeftModal();
                     FinishStage();
                     break;
             }

         });
    }

    private void SetupInitialRightModal()
    {
        titleRightModal.text = "Perhatian!!";
        subtitleRightModal.text = "Kamu dapat menggunakan Blackboard di meja untuk sambil belajar menulis";
        imageRightModal.gameObject.SetActive(true);
    }

    private void SetupRightModalKonsonan()
    {
        titleRightModal.text = "Selamat!!";
        subtitleRightModal.text = "Apakah teman-teman sudah bisa membaca dan tulis lima konsonan Korea yang baru saja kita pelajari? Kalau sudah, mari kita belajar mengombinasikan konsonan dan vokal yang sudah kita pelajari. Silakan lanjut ke pembelajaran kombinasi satu";
        imageRightModal.gameObject.SetActive(false);
    }
    private void SetupRightModalKosakata()
    {
        titleRightModal.text = "Perhatian!!";
        subtitleRightModal.text = "Kamu dapat menggunakan Blackboard di meja untuk  sambil belajar menulis";
        imageRightModal.gameObject.SetActive(true);
        if (!isShowButtonRightModalKosakataButton)
        {
            HideNextLessonButtonInRightModal("SetupRightModalKosakata");
        }
    }
    private void SetupHanguelVowelComponentView()
    {
        hanguelButtonGenerator.Setup(audioSource, hangulDrawerWithGuidenceClass);
        listHangulData = hanguelManager.listHangulData.GetRange(0, 6);
        hanguelButtonGenerator.buttonsPerRow = listHangulData.Count;
        hanguelButtonGenerator.spacing = 5f;
        hanguelButtonGenerator.checkAllHanguelsLearned = (isAllLearned) =>
        {
            rightModalStateButton = RightModalStateButton.konsonan;
            ShowNextLessonButtonInRightModal("SetupHanguelVowelComponentView");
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
            isAllKonsonanLearned = true;
            checkShowNextLessonKombinasiInRightModal();
            rightModalStateButton = RightModalStateButton.combination;
        };
        hanguelButtonGenerator.GenerateButtons(listHangulData);
        SetupRightModalKonsonan();

    }

    private void SetupHanguelContinuousCombinationComponentView()
    {
        hanguelManager.LoadHangulData("HangulJsonDatabaseSesi21");
        hanguelButtonGenerator.buttonsPerRow = 7;
        hanguelButtonGenerator.spacing = 5f;
        listHangulData = hanguelManager.listHangulData.GetRange(0, 30);
        hanguelButtonGenerator.GenerateContinuousButtonsWithParameter(listHangulData, xParameterPathImages, yParameterPathImages);
        // hanguelButtonGenerator.OnShowGameObjectContinuous();


    }

    private void SetupHanguelKosakataComponentView()
    {
        kosakataGenerator.Setup(audioSource, hangulDrawerWithGuidenceClass);
        hanguelManager.LoadHangulData("HangulJsonDatabaseSesi22");
        kosakataGeneratorRectTransform = kosakataGenerator.GetComponent<RectTransform>();
        kosakataGeneratorRectTransform.anchoredPosition3D = new Vector3(0, -8.7f, 0);
        kosakataGenerator.checkAllHanguelsLearned = (isAllLearned) =>
        {
            isShowButtonRightModalKosakataButton = true;
            rightModalStateButton = RightModalStateButton.finishStage;
            ShowNextLessonButtonInRightModal("SetupHanguelKosakataComponentView All Finished");
        };
        kosakataGenerator.buttonsPerRow = 4;
        kosakataGenerator.spacing = new Vector2(20, 10);
        kosakataGenerator.cellSize = new Vector2(63, 73);
        listHangulData = hanguelManager.listHangulData.GetRange(0, 12);
        kosakataGenerator.GenerateHangulPrefabs(listHangulData, indonesianTranslationsforKosakata);

        // kosakataGenerator.OnShowGameObject();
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

    private void SetupDataMainModal()
    {
        rectTransformKV = canvasGroupKV.GetComponent<RectTransform>();
    }

    public void OnStartCourse()
    {

        if (!isFinishAnimationModal)
        {
            return;
        }

        if (currentListofListHangulDataIndex == 0)
        {
            isFinishAnimationModal = false;


            Vector2 endSizeCanvas = new(300, 150); // 150, 100
            Vector2 endPositionCanvas = new(0, 56); // 0, 2
            endPositionTitle = new(0, 25); // 0,0
            endPositionSubtitle = new(0, 32); // 0,5
            Vector2 endSizeSubtitle = new(295, 50); // 170, 50
            Vector3 endPositionRightModal = new(3.89f, 2.99f, 2.97f);
            Vector3 endPositionCloseButton = new(130, 56, -1);


            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                ShowBackgroundHangeul();
                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_2.mp3", audioSource);
                ThirdAnimation(time: 18000);
                canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
                closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);
                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
                {
                    isFinishAnimationModal = true;

                });
                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
                textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
                textAnimationScript.OnNextAnimation();
                hanguelButtonGenerator.OnShowGameObject();
                rightModalRect.DOAnchorPos3D(endPositionRightModal, 2f).SetEase(Ease.OutQuint);
                ShowRightModal();


            });

            Color targetColor = tmpTextButton.color;
            backgroundModalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButtonRectTransform.gameObject.SetActive(false);
                });




        }
        else if (currentListofListHangulDataIndex == 1)
        {
            isFinishAnimationModal = false;
            previousRectTransform.gameObject.SetActive(true);


            isReadyToShowRightModal = true;
            checkShowNextLessonKombinasiInRightModal();

            Vector2 endSizeCanvas = new(300, 150); // 200, 125
            endPositionTitle = new(26, 25); // 26, 8
            endPositionSubtitle = new(0, 28); // 0, 31
            Vector2 endSizeSubtitle = new(295, 50); // 200, 50
            checkIconImage.gameObject.SetActive(false);
            Vector3 endPositionCloseButton = new(130, 56, -1);


            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
           {
               PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_4.mp3", audioSource);
               ThirdAnimation(time: 20000);
               ShowBackgroundHangeul();
               closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);

               titleTMP.text = "Konsonan";
               subtitleTMP.alignment = TextAlignmentOptions.TopLeft;
               titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
               {
                   isFinishAnimationModal = true;

               });
               subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
               subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
               textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
               hanguelButtonGenerator.OnShowGameObject();
               textAnimationScript.OnNextAnimation();
           });

            Color targetColor = tmpTextButton.color;
            backgroundModalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButtonRectTransform.gameObject.SetActive(false);
                });
        }
        else if (currentListofListHangulDataIndex == 2)
        {
            Vector2 endSizeCanvas = new(300, 150); // 150, 100
            // Vector2 endPositionCanvas = new(0, 56); // 0, 2
            endPositionTitle = new(-10, 25); // 0,0
            endPositionSubtitle = new(0, 30); // 0,5
            Vector2 endSizeSubtitle = new(295, 50); // 170, 50
            Vector3 endPositionRightModal = new(3.89f, 2.99f, 2.97f);
            Vector2 endPositionButton = new(110, -50); // 51.4f, -35
            canvasGroupKV.gameObject.SetActive(true);
            rectTransformKV.localScale = Vector3.zero;
            Vector3 endPositionCloseButton = new(130, 56, -1);


            previousRectTransform.gameObject.SetActive(true);


            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_6.mp3", audioSource);
                FirstAnimation(time: 14000);
                subtitleTMP.alignment = TextAlignmentOptions.TopLeft;

                // canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
                closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);

                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
                textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
                textAnimationScript.OnNextAnimation();

                rightModalRect.DOAnchorPos3D(endPositionRightModal, 2f).SetEase(Ease.OutQuint);
                // ShowRightModal();

                canvasGroupKV.DOFade(1, 2).SetEase(Ease.OutQuint);
                rectTransformKV.DOScale(new Vector3(1, 1, 1), 2f).SetEase(Ease.OutQuint);
                modalButtonRectTransform.DOAnchorPos(endPositionButton, 1).SetEase(Ease.OutQuart);



            });
            currentListofListHangulDataIndex += 1;



        }
        else if (currentListofListHangulDataIndex == 3)
        {

            isFinishAnimationModal = false;

            Vector2 endSizeCanvas = new(380, 200); // 150, 100
            Vector2 endSizeSubtitle = new(380, 50); // 170, 50
            endPositionTitle = new(-10, 45.3f); // 0,0
            endPositionSubtitle = new(0, 49); // 0,5
            Vector2 endPositionHanguelButtonGenerator = new(0, -24); // 0, -17.6
            canvasRect.anchorMin = new Vector2(0.5f, 0f);
            canvasRect.anchorMax = new Vector2(0.5f, 0f);
            canvasRect.pivot = new Vector2(0.5f, 0f);
            canvasRect.anchoredPosition = new Vector2(0, -19);

            canvasGroupKV.DOFade(0, 2f).SetEase(Ease.OutQuint);
            rectTransformKV.DOScale(Vector3.zero, 2f).SetEase(Ease.OutQuint).OnComplete(() =>
            {
                canvasGroupKV.gameObject.SetActive(false);

            });
            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                ShowBackgroundHangeul();

                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_7.mp3", audioSource);
                ThirdAnimation(time: 19000);
                subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
                {
                    isFinishAnimationModal = true;

                });
                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
                hanguelButtonGeneratorRectTransform.DOAnchorPos(endPositionHanguelButtonGenerator, 1f).SetEase(Ease.OutQuint);
                textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
                textAnimationScript.OnNextAnimation();
                closeRectTransform.DOAnchorPos3D(new Vector3(160, endPositionTitle.y + 33, -1), 1).SetEase(Ease.OutQuint);
                previousRectTransform.DOAnchorPos3D(new Vector3(-157, endPositionTitle.y + 33, -1), 1).SetEase(Ease.OutQuint);
                hanguelButtonGenerator.OnShowGameObjectContinuous(isFirstCheckingHanguelLearned: true);
            });

            Color targetColor = tmpTextButton.color;
            backgroundModalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButtonRectTransform.gameObject.SetActive(false);
                });

        }
        else if (currentListofListHangulDataIndex == 4)
        {



            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_9.mp3", audioSource);
            SecondAnimation(time: 5000);


            Vector2 endSizeCanvas = new(380, 300); // 150, 100
            Vector2 endSizeSubtitle = new(295, 50); // 170, 50
            Vector3 endPositionRightModal = new(4.44f, 2.94f, 2.78f);
            Vector3 endPositionLeftModal = new(-4.23f, 2.88f, 2.38f);
            endPositionTitle = new(-10, 103.2f); // 0,0
            endPositionSubtitle = new(0, 122.9f); // 0,5
            Vector3 endPositionCloseButton = new(167, 128, -1);
            previousRectTransform.anchoredPosition3D = new Vector3(-157, 127, -1);
            previousRectTransform.gameObject.SetActive(true);

            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                ShowBackgroundHangeul();
                closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);

                subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
                textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
                textAnimationScript.OnNextAnimation();
                SetupRightModalKosakata();
                rightModalRect.DOAnchorPos3D(endPositionRightModal, 2f).SetEase(Ease.OutQuint);
                ShowRightModal();

                leftModalRectTransform.DOAnchorPos3D(endPositionLeftModal, 2f).SetEase(Ease.OutQuint);
                ShowLeftModal();

                kosakataGenerator.OnShowGameObject();

            });

            Color targetColor = tmpTextButton.color;
            backgroundModalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButtonRectTransform.gameObject.SetActive(false);
                });
        }
        else if (currentListofListHangulDataIndex == 5)
        {
            FinishScene();
        }

    }


    public void PreviousStep()
    {
        if (currentListofListHangulDataIndex == 1)
        {
            previousRectTransform.gameObject.SetActive(false);
            currentListofListHangulDataIndex = 0;
            isReadyToShowRightModal = false;
            hanguelButtonGenerator.ClearExistingButtons();
            HideBackgroundHangeul();
            HideRightModal();
            SetupHanguelVowelComponentView();
            SetupInitialRightModal();

            isFinishAnimationModal = false;

            Vector2 endSizeCanvas = new(300, 150); // 150, 100
            Vector2 endPositionCanvas = new(0, 56); // 0, 2
            endPositionTitle = new(0, 25); // 0,0
            endPositionSubtitle = new(0, 32); // 0,5
            Vector2 endSizeSubtitle = new(295, 50); // 170, 50
            Vector3 endPositionRightModal = new(3.89f, 2.99f, 2.97f);
            Vector3 endPositionCloseButton = new(130, 56, -1);


            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                ShowBackgroundHangeul();
                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_2.mp3", audioSource);
                ThirdAnimation(time: 18000);

                canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
                closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);
                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
                {
                    isFinishAnimationModal = true;

                });
                titleTMP.text = "Vokal Tunggal";

                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
                textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
                textAnimationScript.OnCustomIndexAnimation(2);
                hanguelButtonGenerator.OnShowGameObject();
                rightModalRect.DOAnchorPos3D(endPositionRightModal, 2f).SetEase(Ease.OutQuint);
                ShowRightModal();


            });

            Color targetColor = tmpTextButton.color;
            backgroundModalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButtonRectTransform.gameObject.SetActive(false);
                });
        }
        else if (currentListofListHangulDataIndex == 3 && rectTransformKV.gameObject.activeSelf)
        {
            SetupHanguelData();
            currentListofListHangulDataIndex = 1;
            isFinishAnimationModal = false;
            hanguelButtonGenerator.ClearExistingButtons();
            SetupHanguelKonsonanComponentView();

            isReadyToShowRightModal = true;


            Vector2 endSizeCanvas = new(300, 150); // 200, 125
            endPositionTitle = new(26, 25); // 26, 8
            titleTMP.alignment = TextAlignmentOptions.TopLeft;
            endPositionSubtitle = new(0, 28); // 0, 31
            Vector2 endSizeSubtitle = new(295, 50); // 200, 50
            checkIconImage.gameObject.SetActive(false);
            Vector3 endPositionCloseButton = new(130, 56, -1);

            rectTransformKV.DOScale(Vector3.zero, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
                        {
                            canvasGroupKV.gameObject.SetActive(false);

                        });
            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
           {
               PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_4.mp3", audioSource);
               ThirdAnimation(time: 20000);

               ShowBackgroundHangeul();
               closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);

               titleTMP.text = "Konsonan";
               subtitleTMP.alignment = TextAlignmentOptions.TopLeft;
               titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
               {
                   isFinishAnimationModal = true;

               });
               subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
               subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
               textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
               hanguelButtonGenerator.OnShowGameObject();
               textAnimationScript.OnCustomIndexAnimation(2);
           });

            Color targetColor = tmpTextButton.color;
            backgroundModalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButtonRectTransform.gameObject.SetActive(false);
                });
        }
        else if (currentListofListHangulDataIndex == 3 && !rectTransformKV.gameObject.activeSelf)
        {

            HideRightModal();
            HideBackgroundHangeul();
            hanguelButtonGenerator.ClearExistingButtons();
            SetupHanguelContinuousCombinationComponentView();


            Vector2 endSizeCanvas = new(300, 150); // 150, 100
            // Vector2 endPositionCanvas = new(0, 56); // 0, 2
            endPositionTitle = new(-10, 25); // 0,0
            endPositionSubtitle = new(0, 30); // 0,5
            Vector2 endSizeSubtitle = new(295, 50); // 170, 50
            Vector3 endPositionRightModal = new(3.89f, 2.99f, 2.97f);
            Vector2 endPositionButton = new(110, -50); // 51.4f, -35
            canvasGroupKV.gameObject.SetActive(true);
            rectTransformKV.localScale = Vector3.zero;
            Vector3 endPositionCloseButton = new(130, 56, -1);
            Vector3 endPositionPreviousTransform = new(-111, 56, -1);
            hanguelButtonGeneratorRectTransform.anchoredPosition3D = new Vector3(0, -17.6f, 0);
            titleTMP.gameObject.SetActive(false);
            subtitleTMP.gameObject.SetActive(false);
            closeRectTransform.gameObject.SetActive(false);
            previousRectTransform.gameObject.SetActive(false);



            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                canvasRect.anchorMin = new Vector2(0.5f, 0.5f);
                canvasRect.anchorMax = new Vector2(0.5f, 0.5f);
                canvasRect.pivot = new Vector2(0.5f, 0.5f);
                canvasRect.anchoredPosition = new Vector2(0, 56);
                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_6.mp3", audioSource);
                FirstAnimation(time: 14000);

                subtitleTMP.alignment = TextAlignmentOptions.TopLeft;

                // canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
                previousRectTransform.DOAnchorPos(endPositionPreviousTransform, 1).SetEase(Ease.OutQuint);
                closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);

                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
                textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
                textAnimationScript.OnPreviousAnimation();

                rightModalRect.DOAnchorPos3D(endPositionRightModal, 2f).SetEase(Ease.OutQuint);
                // ShowRightModal();

                canvasGroupKV.DOFade(1, 2).SetEase(Ease.OutQuint);
                rectTransformKV.DOScale(new Vector3(1, 1, 1), 2f).SetEase(Ease.OutQuint);
                modalButtonRectTransform.DOAnchorPos(endPositionButton, 1).SetEase(Ease.OutQuart);

                Color targetColor = tmpTextButton.color;
                tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 1f), 1f);
                modalButtonRectTransform.gameObject.SetActive(true);
                titleTMP.gameObject.SetActive(true);
                subtitleTMP.gameObject.SetActive(true);
                closeRectTransform.gameObject.SetActive(true);
                previousRectTransform.gameObject.SetActive(true);



            });
        }
        else if (currentListofListHangulDataIndex == 4)
        {
            currentListofListHangulDataIndex = 3;
            HideBackgroundHangeul();
            kosakataGenerator.ClearContainer();
            hanguelButtonGenerator.ClearExistingButtons();
            HideRightModal();
            HideLeftModal();
            imageRightModal.gameObject.SetActive(false);

            SetupHanguelContinuousCombinationComponentView();

            isFinishAnimationModal = false;

            Vector2 endSizeCanvas = new(380, 200); // 150, 100
            Vector2 endSizeSubtitle = new(380, 50); // 170, 50
            endPositionTitle = new(-10, 45.3f); // 0,0
            endPositionSubtitle = new(0, 49); // 0,5
            Vector2 endPositionHanguelButtonGenerator = new(0, -24); // 0, -17.6
            canvasRect.anchorMin = new Vector2(0.5f, 0f);
            canvasRect.anchorMax = new Vector2(0.5f, 0f);
            canvasRect.pivot = new Vector2(0.5f, 0f);
            canvasRect.anchoredPosition = new Vector2(0, -19);
            titleTMP.gameObject.SetActive(false);
            subtitleTMP.gameObject.SetActive(false);
            closeRectTransform.gameObject.SetActive(false);
            previousRectTransform.gameObject.SetActive(false);


            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                ShowBackgroundHangeul();
                titleTMP.gameObject.SetActive(true);
                subtitleTMP.gameObject.SetActive(true);
                closeRectTransform.gameObject.SetActive(true);
                previousRectTransform.gameObject.SetActive(true);
                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_7.mp3", audioSource);
                ThirdAnimation(time: 19000);

                subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
                hanguelButtonGeneratorRectTransform.DOAnchorPos(endPositionHanguelButtonGenerator, 1f).SetEase(Ease.OutQuint);
                textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
                textAnimationScript.OnCustomIndexAnimation(2);
                hanguelButtonGenerator.OnShowGameObjectContinuous(isFirstCheckingHanguelLearned: true);
            });


        }
    }


    private void NextLessonIntoKonsonan()
    {
        isFinishAnimationModal = false;
        Vector2 endSizeCanvas = new(200, 125); // 300, 150
        endPositionTitle = new(26, 10); // 0,25
        endPositionSubtitle = new(0, 31); // 0, 26
        Vector2 endSizeSubtitle = new(200, 50); // 295, 50
        Vector2 endPositionButton = new(72.4f, -40); // 51.4f, -35 
        Vector3 initialPositionRightModal = new Vector3(2.5f, 3.11f, 3.46f);
        Vector3 endPositionCloseButton = new(83, 44, -1);
        closeRectTransform.gameObject.SetActive(false);


        titleTMP.gameObject.SetActive(false);
        subtitleTMP.gameObject.SetActive(false);
        HideRightModal();

        titleTMP.text = "Selamat";
        titleTMP.rectTransform.anchoredPosition = endPositionTitle;
        subtitleTMP.rectTransform.anchoredPosition = endPositionSubtitle;
        subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
        subtitleTMP.alignment = TextAlignmentOptions.Center;
        modalButtonRectTransform.anchoredPosition = endPositionButton;
        rightModalRect.anchoredPosition = initialPositionRightModal;
        closeRectTransform.anchoredPosition = endPositionCloseButton;

        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
       {
           closeRectTransform.gameObject.SetActive(true);

           PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/selamatTinggi.mp3", audioSource, () =>
             {
                 PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_3.mp3", audioSource);
             });
           FirstAnimation(time: 2000);
           isFinishAnimationModal = true;

           checkIconImage.gameObject.SetActive(true);
           checkIconImage.rectTransform.sizeDelta = new(0, 0);
           checkIconImage.rectTransform.DOSizeDelta(new Vector2(73, 73), 1f).SetEase(Ease.OutQuint);
           backgroundModalButton.DOFade(1f, 1f).SetEase(Ease.OutQuint);
           Color targetColor = tmpTextButton.color;
           tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 1f), 1f);
           modalButtonRectTransform.gameObject.SetActive(true);
           titleTMP.gameObject.SetActive(true);
           titleTMP.alpha = 0f;
           titleTMP.DOFade(1f, .4f).SetEase(Ease.InQuint);
           subtitleTMP.rectTransform.gameObject.SetActive(true);
           textAnimationScript.OnNextAnimation();

       });
    }

    private void NextLessonIntoCombination()
    {
        isFinishAnimationModal = false;

        Vector2 endSizeCanvas = new(200, 125); // 300, 150
        endPositionTitle = new(-10, 5); // 0,25
        endPositionSubtitle = new(0, 20); // 0, 26
        Vector2 endSizeSubtitle = new(200, 50); // 295, 50
        Vector2 endPositionButton = new(72.4f, -40); // 51.4f, -35 
        Vector3 initialPositionRightModal = new Vector3(2.5f, 3.11f, 3.46f);
        Vector3 endPositionCloseButton = new(83, 44, -1);
        closeRectTransform.gameObject.SetActive(false);


        checkIconImage.gameObject.SetActive(false);
        titleTMP.gameObject.SetActive(false);
        subtitleTMP.gameObject.SetActive(false);
        HideRightModal();


        titleTMP.text = "Kombinasi Suku Kata";
        titleTMP.rectTransform.anchoredPosition = endPositionTitle;
        subtitleTMP.rectTransform.anchoredPosition = endPositionSubtitle;
        subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
        subtitleTMP.alignment = TextAlignmentOptions.Center;
        modalButtonRectTransform.anchoredPosition = endPositionButton;
        rightModalRect.anchoredPosition = initialPositionRightModal;
        closeRectTransform.anchoredPosition = endPositionCloseButton;
        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
       {
           closeRectTransform.gameObject.SetActive(true);


           PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/kombinasiSukuKata.mp3", audioSource, () =>
                {
                    PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_5.mp3", audioSource);
                });
           SecondAnimation(time: 7000);
           isFinishAnimationModal = true;

           checkIconImage.rectTransform.sizeDelta = new(0, 0);
           checkIconImage.rectTransform.DOSizeDelta(new Vector2(73, 73), 1f).SetEase(Ease.OutQuint);
           backgroundModalButton.DOFade(1f, 1f).SetEase(Ease.OutQuint);
           Color targetColor = tmpTextButton.color;
           tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 1f), 1f);
           modalButtonRectTransform.gameObject.SetActive(true);
           titleTMP.gameObject.SetActive(true);
           titleTMP.alpha = 0f;
           titleTMP.DOFade(1f, .4f).SetEase(Ease.InQuint);
           subtitleTMP.rectTransform.gameObject.SetActive(true);
           textAnimationScript.OnNextAnimation();

       });
    }

    private void NextLessonIntoKosakata()
    {

        Vector2 endSizeCanvas = new(200, 125); // 300, 150
        endPositionTitle = new(-10, 12.3f); // 0,25
        endPositionSubtitle = new(0, 20); // 0, 26
        Vector2 endSizeSubtitle = new(200, 50); // 295, 50
        Vector2 endPositionButton = new(72.4f, -40); // 51.4f, -35 
        Vector3 initialPositionRightModal = new Vector3(2.5f, 3.11f, 3.46f);
        Vector3 endPositionCloseButton = new(83, 44, -1);
        closeRectTransform.gameObject.SetActive(false);

        checkIconImage.gameObject.SetActive(false);
        titleTMP.gameObject.SetActive(false);
        subtitleTMP.gameObject.SetActive(false);
        HideRightModal();


        titleTMP.text = "Kosakata";
        titleTMP.alignment = TextAlignmentOptions.Center;
        titleTMP.rectTransform.anchoredPosition = endPositionTitle;
        subtitleTMP.rectTransform.anchoredPosition = endPositionSubtitle;
        subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
        subtitleTMP.alignment = TextAlignmentOptions.Center;
        modalButtonRectTransform.anchoredPosition = endPositionButton;
        rightModalRect.anchoredPosition = initialPositionRightModal;
        closeRectTransform.anchoredPosition = endPositionCloseButton;


        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
       {
           closeRectTransform.gameObject.SetActive(true);

           PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/kosakata.mp3", audioSource, () =>
              {
                  PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_8.mp3", audioSource);
              });
           FirstAnimation(time: 8000);
           checkIconImage.rectTransform.sizeDelta = new(0, 0);
           checkIconImage.rectTransform.DOSizeDelta(new Vector2(73, 73), 1f).SetEase(Ease.OutQuint);
           backgroundModalButton.DOFade(1f, 1f).SetEase(Ease.OutQuint);
           Color targetColor = tmpTextButton.color;
           tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 1f), 1f);
           modalButtonRectTransform.gameObject.SetActive(true);
           titleTMP.gameObject.SetActive(true);
           titleTMP.alpha = 0f;
           titleTMP.DOFade(1f, .4f).SetEase(Ease.InQuint);
           subtitleTMP.rectTransform.gameObject.SetActive(true);
           textAnimationScript.OnNextAnimation();

       });
    }

    private void FinishStage()
    {
        Vector2 endSizeCanvas = new(200, 125); // 300, 150
        endPositionTitle = new(-10, 12.3f); // 0,25
        endPositionSubtitle = new(0, 20); // 0, 26
        Vector2 endSizeSubtitle = new(200, 50); // 295, 50
        Vector2 endPositionButton = new(0, -35);
        Vector2 endSizeButton = new(150, 47);
        Vector2 endSizeButtonGameObject = new(180, 85);
        Vector3 endPositionCloseButton = new(83, 44, -1);
        closeRectTransform.gameObject.SetActive(false);

        titleTMP.text = "Selamat";
        titleTMP.alignment = TextAlignmentOptions.Center;
        titleTMP.rectTransform.anchoredPosition = endPositionTitle;
        subtitleTMP.rectTransform.anchoredPosition = endPositionSubtitle;
        subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
        subtitleTMP.alignment = TextAlignmentOptions.Center;
        modalButtonRectTransform.anchoredPosition = endPositionButton;
        kosakataGenerator.ClearContainer();
        closeRectTransform.anchoredPosition = endPositionCloseButton;
        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
      {
          closeRectTransform.gameObject.SetActive(true);

          PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul1and2/scene2_10.mp3", audioSource);
          FirstAnimation(time: 6000);
          checkIconImage.rectTransform.sizeDelta = new(0, 0);
          checkIconImage.rectTransform.DOSizeDelta(new Vector2(73, 73), 1f).SetEase(Ease.OutQuint);
          backgroundModalButton.DOFade(1f, 1f).SetEase(Ease.OutQuint);
          Color targetColor = tmpTextButton.color;
          tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 1f), 1f);
          modalButtonRectTransform.gameObject.SetActive(true);
          titleTMP.gameObject.SetActive(true);
          titleTMP.alpha = 0f;
          titleTMP.DOFade(1f, .4f).SetEase(Ease.InQuint);
          subtitleTMP.rectTransform.gameObject.SetActive(true);
          textAnimationScript.OnNextAnimation();




      });
        buttonRectTransform.DOSizeDelta(endSizeButton, 1f).SetEase(Ease.OutBack);
        modalButtonRectTransform.DOSizeDelta(endSizeButtonGameObject, 1f).SetEase(Ease.OutBack);
        buttonTextMainModal.text = "Selesai";

        currentListofListHangulDataIndex += 1;


    }

    private void ShowNextLessonButtonInRightModal(string resource)
    {
        nextButtonRightModalCanvasGroup.alpha = 0;
        nextButtonRightModalRectTransform.localScale = Vector3.zero;
        nextButtonRightModalCanvasGroup.gameObject.SetActive(true);
        nextButtonRightModalCanvasGroup.DOFade(1, 1).SetEase(Ease.OutQuint);
        nextButtonRightModalRectTransform.DOScale(new Vector3(0.3936928f, 0.3936928f, 0.3936928f), 1f).SetEase(Ease.OutQuint);

    }

    private void HideNextLessonButtonInRightModal(string resource)
    {

        nextButtonRightModalCanvasGroup.gameObject.SetActive(false);
    }
    private void checkShowNextLessonKombinasiInRightModal()
    {
        if (isReadyToShowRightModal && isAllKonsonanLearned)
        {
            ShowNextLessonKombinasiInRightModal();
        }
    }

    private void ShowNextLessonKombinasiInRightModal()
    {
        Vector3 endPositionRightModal = new(3.89f, 2.99f, 2.97f);
        rightModalRect.DOAnchorPos3D(endPositionRightModal, 2f).SetEase(Ease.OutQuint);
        ShowRightModal();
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


    private void ShowRightModal()
    {
        rightModalCanvasGroup.gameObject.SetActive(true);
        rightModalCanvasGroup.alpha = 0f;
        rightModalCanvasGroup.DOFade(1f, 1.3f).SetEase(Ease.InSine);
    }

    private void HideRightModal()
    {
        rightModalCanvasGroup.gameObject.SetActive(false);

    }

    private void ShowLeftModal()
    {
        leftModalCanvasGroup.gameObject.SetActive(true);
        leftModalCanvasGroup.alpha = 0f;
        leftModalCanvasGroup.DOFade(1, 1.3f).SetEase(Ease.InSine);
    }

    private void HideLeftModal()
    {
        leftModalCanvasGroup.gameObject.SetActive(false);
    }

    private void UpdateCanvasRectTransformWithTitleandSubtitle(Vector2 endSizeCanvas, Vector2 endPositionTitle, Vector2 endPositionSubtitle, Action onComplete)
    {

        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                closeRectTransform.DOAnchorPos3D(new Vector3(160, endPositionTitle.y + 33, -1), 1).SetEase(Ease.OutQuint);
                previousRectTransform.DOAnchorPos3D(new Vector3(-157, endPositionTitle.y + 33, -1), 1).SetEase(Ease.OutQuint);
                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
                onComplete.Invoke();
            });
    }

    private void FinishScene()
    {

        GameManager.Instance.UpdateLevel(4);
        GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz1", delayToFadeOut: 3);
    }

    private void ShowBackgroundHangeul()
    {
        backgroundHangeulCanvasGroup.gameObject.SetActive(true);
        backgroundHangeulCanvasGroup.DOFade(1, 1f).SetEase(Ease.OutQuint);

    }

    private void HideBackgroundHangeul()
    {
        backgroundHangeulCanvasGroup.alpha = 0;
        backgroundHangeulCanvasGroup.gameObject.SetActive(false);

    }

    private async void FirstAnimation(int time = 10000)
    {
        // Cancel any previous animation
        CancelCurrentAnimation();

        // Create new cancellation token for this animation
        animationCancellationToken = new CancellationTokenSource();

        try
        {
            ResetAllAnimations();

            await Task.Delay(500, animationCancellationToken.Token);

            animator.SetBool("Talk", true);
            await Task.Delay(1000, animationCancellationToken.Token);

            animator.SetBool("RaisingHand", true);
            await Task.Delay(time, animationCancellationToken.Token);

            animator.SetBool("Talk", false);
            animator.SetBool("Idle", true);
            animator.SetBool("RaisingHand", false);
        }
        catch (OperationCanceledException)
        {
            // Animation was cancelled - this is expected
            Debug.Log("FirstAnimation cancelled");
        }
    }

    private async void SecondAnimation(int time = 10000)
    {
        // Cancel any previous animation
        CancelCurrentAnimation();

        // Create new cancellation token for this animation
        animationCancellationToken = new CancellationTokenSource();

        try
        {
            // Reset all first
            ResetAllAnimations();

            await Task.Delay(500, animationCancellationToken.Token);

            animator.SetBool("Talk", true);
            await Task.Delay(1000, animationCancellationToken.Token);

            animator.SetBool("TalkV2", true);
            await Task.Delay(time, animationCancellationToken.Token);

            animator.SetBool("Talk", false);
            animator.SetBool("Idle", true);
            animator.SetBool("TalkV2", false);
        }
        catch (OperationCanceledException)
        {
            // Animation was cancelled - this is expected
            Debug.Log("SecondAnimation cancelled");
        }
    }

    private async void ThirdAnimation(int time = 10000)
    {
        // Cancel any previous animation
        CancelCurrentAnimation();

        // Create new cancellation token for this animation
        animationCancellationToken = new CancellationTokenSource();

        try
        {


            // Reset all first
            ResetAllAnimations();
            await Task.Delay(500, animationCancellationToken.Token);

            animator.SetBool("TalkV2", true);

            await Task.Delay(1000, animationCancellationToken.Token);
            animator.SetBool("Talk", true);
            animator.SetBool("RaisingHand", true);
            await Task.Delay(time, animationCancellationToken.Token);

            animator.SetBool("RaisingHand", false);
            animator.SetBool("Talk", false);
            animator.SetBool("Idle", true);
            animator.SetBool("TalkV2", false);
        }
        catch (OperationCanceledException)
        {
            // Animation was cancelled - this is expected
            Debug.Log("SecondAnimation cancelled");
        }
    }

    private void CancelCurrentAnimation()
    {
        if (animationCancellationToken != null)
        {
            animationCancellationToken.Cancel();
            animationCancellationToken.Dispose();
            animationCancellationToken = null;
        }
    }

    private void ResetAllAnimations()
    {
        animator.SetBool("Idle", false);
        animator.SetBool("Talk", false);
        animator.SetBool("TalkV2", false);
        animator.SetBool("RaisingHand", false);
    }

    // Don't forget to clean up when object is destroyed
    private void OnDestroy()
    {
        CancelCurrentAnimation();
    }




}


/* 
Map Continuous Sesi 2
1. title = 55.3, subtitle 61, playinghanguel = 0, -34  ==> 220
2. title = 79.3, subtitle 84, playinghanguel = 0, -32  ==> 260
3. title = 100.3, subtitle 106, playinghanguel = 0, -29  ==> 300
4. title = 122.3, subtitle 129, playinghanguel = 0, -27  ==> 340

*/