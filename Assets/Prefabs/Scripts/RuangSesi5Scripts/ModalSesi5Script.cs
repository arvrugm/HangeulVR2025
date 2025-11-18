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

public class ModalSesi5Script : MonoBehaviour
{

    private enum RightModalStateButton

    {
        konsonanPart1,
        konsonanPart2,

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


    [SerializeField] private CanvasGroup rightModalCanvasGroup;
    private RectTransform rightModalRect;
    private TextMeshProUGUI titleRightModal;
    private TextMeshProUGUI subtitleRightModal;
    private Image imageRightModal;
    private Button buttonRightModal;
    private bool isReadyToShowRightModal = false;
    private bool isAllKonsonanLearned = false;
    [SerializeField] private Transform spawnPoint;

    private RightModalStateButton rightModalStateButton = RightModalStateButton.konsonanPart1;
    [SerializeField] private RectTransform previousRectTransform;

    [SerializeField] private GameObject drawingQuestionWhiteboardAttachmentGameObject;
    private Image drawingQuestionWhiteboardAttachment;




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


    [SerializeField] private Image backgroundmodalButton;

    [SerializeField] private Image checkIconImage;


    [SerializeField] private GameObject textAnimationObject;

    [SerializeField] private HangulDrawerWithGuidence hangulDrawerWithGuidenceClass;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private HanguelButtonGenerator hanguelButtonGenerator;
    private RectTransform hanguelButtonGeneratorRectTransform;
    [SerializeField] private CanvasGroup canvasGroupKV;
    private RectTransform rectTransformKV;


    private List<HangulData> listHangulData = new List<HangulData>();
    private int currentListofListHangulDataIndex = 0;
    private GameManager gameManager;

    [SerializeField] private CanvasGroup leftModalCanvasGroup;
    private RectTransform leftModalRectTransform;

    Vector2 endPositionTitle = new(0, 0);
    Vector2 endPositionSubtitle = new(0, 0);

    [SerializeField] private KosakataGenerator kosakataGenerator;
    private RectTransform kosakataGeneratorRectTransform;
    private bool isShowButtonRightModalKosakataButton = false;
    private bool isFinishAnimationModal = true;




    List<string> indonesianTranslationsforKosakata = new List<string>
    {
        "Kaos",
        "Kamera",
        "Tomat",
        "Apartemen",
        "Anggur",
        "Kelinci",
        "Gajah",
        "Belalang",
        "Akar",
        "Ayah",
        "Sampah",
        "Sup"
    };



    private HanguelManager hanguelManager;




    private AnimateText textAnimationScript;


    private void SetMockGameManagerAndUserData()
    {

        // gameManager = gameObject.AddComponent<GameManager>();
        gameManager = GameManager.Instance;

        // gameManager.currentSelectedSlotGame = 0;
        // List<string> secondGameData = new() { "ㅏ", "ㅓ", "ㅗ", "ㅜ", "ㅡ", "ㅣ", "ㅇ", "ㄱ", "ㄴ", "ㄷ", "ㄹ", "아", "어", "이", "오", "우", "으", "가", "거", "기", "고", "구", "그", "나", "너", "니", "노", "누", "느", "다", "더", "디", "도", "두", "드", "라", "러", "리", "로", "루", "르", "아이", "오이", "아가", "가구", "구두", "고기", "나", "나이", "나라", "다리", "라디오", "거리" };
        // List<string> thirdGameData = new() { "ㅑ", "ㅕ", "ㅛ", "ㅠ", "ㅁ", "ㅂ", "ㅅ", "ㅈ", "ㅎ", "먀", "며", "묘", "뮤", "뱌", "벼", "뵤", "뷰", "샤", "셔", "쇼", "슈", "쟈", "져", "죠", "쥬", "햐", "혀", "효", "휴", "나라", "가구", "나무", "모자", "다리미", "바나나", "버스", "바지", "사자", "서류", "시소", "여자", "휴지", "주스" };
        // List<string> fourthGameData = new List<string> { "ㅐ", "ㅒ", "ㅔ", "ㅖ", "ㅘ", "ㅙ", "ㅚ", "ㅝ", "ㅞ", "ㅟ", "ㅢ", "무지개", "베개", "얘기", "시계", "사과", "화가", "돼지", "교회", "더워요", "스웨터", "가위", "의자" };
        // List<string> fiveGameData = new() { "ㅊ", "ㅋ", "ㅌ", "ㅍ", "ㄲ", "ㄸ", "ㅃ", "ㅆ", "ㅉ", "티셔츠", "카메라", "토마토", "아파트", "포도", "토끼", "코끼리", "메뚜기", "뿌리", "아빠", "쓰레기", "찌개" };
        // List<string> totalAll = new(secondGameData);
        // totalAll.AddRange(thirdGameData);
        // totalAll.AddRange(fourthGameData);
        // totalAll.AddRange(fiveGameData);
        // gameManager.SaveUserGameData("test", 13, 1023823, totalAll, true);

        // gameManager.LoadUserGameData(0);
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

        SetupHanguelKonsonanComponentView();
        // SetupHanguelContinuousCombinationComponentView();

        SetupDataMainModal();
        SetupAlertExitToMenuGame();
        StartDrawingSetup();

    }
    async void Start()
    {
        await playFirstSound();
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
        PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/konsonanKetiga.mp3", audioSource, () =>
           {
               PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/scene5_1.mp3", audioSource);
           });
        FirstAnimation(time: 6000);
    }

    private void SetupHanguelData()
    {
        hanguelManager = GameManager.Instance.hanguelManager;
        hanguelManager.LoadHangulData("HangulJsonDatabaseSesi5");
        hanguelButtonGeneratorRectTransform = hanguelButtonGenerator.GetComponent<RectTransform>();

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
    private void SetupLeftModal()
    {
        leftModalRectTransform = leftModalCanvasGroup.GetComponent<RectTransform>();
        leftModalRectTransform.anchoredPosition3D = new Vector3(-3.4f, 3f, 2.83f);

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
                 case RightModalStateButton.konsonanPart2:
                     NextLessonIntoKonsonanPart2();
                     hanguelButtonGenerator.ClearExistingButtons();
                     HideBackgroundHangeul();
                     SetupHanguelKonsonanPart2ComponentView();
                     currentListofListHangulDataIndex += 1;
                     break;
                 case RightModalStateButton.kosakata:
                     // IMPORTANT: 
                     //  GameManager.Instance.SwitchPosition(spawnPoint, () =>
                     //  {
                     Vector3 endPositionRightModal = new(3.89f, 2.99f, 2.97f);
                     HideRightModal();
                     rightModalRect.anchoredPosition3D = endPositionRightModal;
                     hanguelButtonGenerator.ClearExistingButtons();
                     HideBackgroundHangeul();

                     SetupHanguelKosakataComponentView();
                     NextLessonIntoKosaKata();
                     previousRectTransform.gameObject.SetActive(false);

                     //  });
                     //  NextLessonIntoCombination();
                     //  HideRightModal();
                     //  hanguelButtonGenerator.ClearExistingButtons();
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

    private void SetupRightModalKonsonan()
    {
        titleRightModal.text = "Selamat!!";
        subtitleRightModal.text = "Apakah teman-teman sudah bisa membaca dan tulis 9 Konsonan Korea yang baru saja kita pelajari? Kalau sudah, mari kita belajar membentuk kosakata dari Konsonan dan Vokal yang sudah kita pelajari sebelumnya. Silakan lanjut ke pembelajaran kosakata keempat";
        imageRightModal.gameObject.SetActive(false);
    }

    private void SetupRightModalKosakata()
    {
        titleRightModal.text = "Perhatian!!";
        subtitleRightModal.text = "Kamu dapat menggunakan Blackboard di meja untuk  sambil belajar menulis";
        imageRightModal.gameObject.SetActive(true);
        if (!isShowButtonRightModalKosakataButton)
        {
            HideNextLessonButtonInRightModal();
        }
    }

    private void HideNextLessonButtonInRightModal()
    {
        nextButtonRightModalCanvasGroup.gameObject.SetActive(false);
    }

    private void SetupHanguelKonsonanComponentView()
    {
        hanguelButtonGenerator.Setup(audioSource, hangulDrawerWithGuidenceClass);
        listHangulData = hanguelManager.listHangulData.GetRange(0, 5);
        hanguelButtonGenerator.buttonsPerRow = listHangulData.Count;
        hanguelButtonGenerator.spacing = 5f;
        hanguelButtonGenerator.checkAllHanguelsLearned = (isAllLearned) =>
        {
            rightModalStateButton = RightModalStateButton.konsonanPart2;
            ShowNextLessonButtonInRightModal();
        };
        hanguelButtonGenerator.GenerateButtons(listHangulData);
    }


    private void SetupHanguelKonsonanPart2ComponentView()
    {
        listHangulData = hanguelManager.listHangulData.GetRange(5, 4);
        hanguelButtonGenerator.buttonsPerRow = listHangulData.Count;
        hanguelButtonGenerator.spacing = 5f;
        hanguelButtonGenerator.checkAllHanguelsLearned = (isAllLearned) =>
        {
            isAllKonsonanLearned = true;
            checkShowNextLessonKombinasiInRightModal();
            rightModalStateButton = RightModalStateButton.kosakata;
        };
        hanguelButtonGenerator.GenerateButtons(listHangulData);
        SetupRightModalKonsonan();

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
            endPositionSubtitle = new(0, 27); // 0,5
            Vector2 endSizeSubtitle = new(295, 50); // 170, 50
            Vector3 endPositionRightModal = new(3.89f, 2.99f, 2.97f);
            Vector3 endPositionCloseButton = new(130, 56, -1);


            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/scene5_2.mp3", audioSource);
                ThirdAnimation(time: 14000);
                ShowBackgroundHangeul();
                closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);

                canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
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
            backgroundmodalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButtonRectTransform.gameObject.SetActive(false);
                });




        }
        else if (currentListofListHangulDataIndex == 1)
        {
            previousRectTransform.gameObject.SetActive(true);

            isFinishAnimationModal = false;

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
               ShowBackgroundHangeul();
               closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);

               PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/scene5_4.mp3", audioSource);
               ThirdAnimation(time: 20000);
               titleTMP.text = "Konsonan Ketiga";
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
            backgroundmodalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButtonRectTransform.gameObject.SetActive(false);
                });
        }

        else if (currentListofListHangulDataIndex == 2)
        {
            Vector2 endSizeCanvas = new(380, 300); // 150, 100
            Vector3 endPositionCanvas = new(0, 131f, 3.3f);
            Vector2 endSizeSubtitle = new(295, 50); // 170, 50
            Vector3 endPositionRightModal = new(4.44f, 2.94f, 2.78f);
            Vector3 endPositionLeftModal = new(-4.23f, 2.88f, 2.38f);
            endPositionTitle = new(-10, 103.2f); // 0,0
            endPositionSubtitle = new(0, 122.9f); // 0,5
            Vector3 endPositionCloseButton = new(167, 128, -1);
            previousRectTransform.anchoredPosition3D = new Vector3(-157, 127, -1);
            previousRectTransform.gameObject.SetActive(true);



            canvasRect.DOAnchorPos3D(endPositionCanvas, 1f).SetEase(Ease.OutBack);
            canvasRect.DOSizeDelta(endSizeCanvas, 1.1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/scene5_6.mp3", audioSource);
                SecondAnimation(time: 4000);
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
            backgroundmodalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButtonRectTransform.gameObject.SetActive(false);
                });

        }
        else if (currentListofListHangulDataIndex == 3)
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
            SetupHanguelKonsonanComponentView();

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
                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/scene5_2.mp3", audioSource);
                ThirdAnimation(time: 14000);
                canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
                closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);
                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
                {
                    isFinishAnimationModal = true;

                });
                titleTMP.text = "Konsonan Ketiga";
                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
                textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
                textAnimationScript.OnCustomIndexAnimation(2);
                hanguelButtonGenerator.OnShowGameObject();
                rightModalRect.DOAnchorPos3D(endPositionRightModal, 2f).SetEase(Ease.OutQuint);
                ShowRightModal();


            });

            Color targetColor = tmpTextButton.color;
            backgroundmodalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButtonRectTransform.gameObject.SetActive(false);
                });
        }
        else if (currentListofListHangulDataIndex == 2)
        {
            SetupHanguelData();
            currentListofListHangulDataIndex = 1;
            HideBackgroundHangeul();
            kosakataGenerator.ClearContainer();
            hanguelButtonGenerator.ClearExistingButtons();
            HideRightModal();
            HideLeftModal();
            isReadyToShowRightModal = true;
            imageRightModal.gameObject.SetActive(false);
            SetupHanguelKonsonanPart2ComponentView();
            ShowNextLessonButtonInRightModal();

            isFinishAnimationModal = false;

            checkShowNextLessonKombinasiInRightModal();

            Vector2 endSizeCanvas = new(300, 150); // 200, 125
            Vector2 endPositionCanvas = new(0, 56); // 0, 2

            endPositionTitle = new(26, 25); // 26, 8
            endPositionSubtitle = new(0, 28); // 0, 31
            Vector2 endSizeSubtitle = new(295, 50); // 200, 50
            checkIconImage.gameObject.SetActive(false);
            Vector3 endPositionCloseButton = new(130, 56, -1);
            titleTMP.alignment = TextAlignmentOptions.TopLeft;
            subtitleTMP.alignment = TextAlignmentOptions.TopLeft;
            titleTMP.gameObject.SetActive(false);
            subtitleTMP.gameObject.SetActive(false);
            closeRectTransform.gameObject.SetActive(false);
            previousRectTransform.gameObject.SetActive(false);


            canvasRect.DOAnchorPos3D(endPositionCanvas, 1f).SetEase(Ease.OutBack);

            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
           {


               ShowBackgroundHangeul();
               closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);
               titleTMP.gameObject.SetActive(true);
               subtitleTMP.gameObject.SetActive(true);
               closeRectTransform.gameObject.SetActive(true);
               previousRectTransform.gameObject.SetActive(true);
               previousRectTransform.DOAnchorPos3D(new Vector3(-117, endPositionTitle.y + 33, -1), 1).SetEase(Ease.OutQuint);



               PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/scene5_4.mp3", audioSource);
               ThirdAnimation(time: 20000);
               titleTMP.text = "Konsonan Ketiga";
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
            backgroundmodalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButtonRectTransform.gameObject.SetActive(false);
                });
        }


    }


    private void SetupInitialRightModal()
    {
        titleRightModal.text = "Perhatian!!";
        subtitleRightModal.text = "Kamu dapat menggunakan Blackboard di meja untuk sambil belajar menulis";
        imageRightModal.gameObject.SetActive(true);
    }


    private void NextLessonIntoKonsonanPart2()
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
        previousRectTransform.gameObject.SetActive(false);



        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
       {
           closeRectTransform.gameObject.SetActive(true);

           PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/selamatTinggi.mp3", audioSource, () =>
                      {
                          PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/scene5_3.mp3", audioSource);
                      });
           SecondAnimation(time: 6000);
           isFinishAnimationModal = true;

           checkIconImage.gameObject.SetActive(true);
           checkIconImage.rectTransform.sizeDelta = new(0, 0);
           checkIconImage.rectTransform.DOSizeDelta(new Vector2(73, 73), 1f).SetEase(Ease.OutQuint);
           backgroundmodalButton.DOFade(1f, 1f).SetEase(Ease.OutQuint);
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

    private void SetupHanguelKosakataComponentView()
    {
        kosakataGenerator.Setup(audioSource, hangulDrawerWithGuidenceClass);
        hanguelManager.LoadHangulData("HangulJsonDatabaseSesi52");
        kosakataGeneratorRectTransform = kosakataGenerator.GetComponent<RectTransform>();
        kosakataGeneratorRectTransform.anchoredPosition3D = new Vector3(0, -8.7f, 0);
        kosakataGenerator.checkAllHanguelsLearned = (isAllLearned) =>
       {
           isShowButtonRightModalKosakataButton = true;
           rightModalStateButton = RightModalStateButton.finishStage;
           ShowNextLessonButtonInRightModal();
       };
        kosakataGenerator.buttonsPerRow = 4;
        kosakataGenerator.spacing = new Vector2(20, 10);
        kosakataGenerator.cellSize = new Vector2(63, 73);
        listHangulData = hanguelManager.listHangulData.GetRange(0, 12);
        kosakataGenerator.GenerateHangulPrefabs(listHangulData, indonesianTranslationsforKosakata);

        // kosakataGenerator.OnShowGameObject();
    }

    private void NextLessonIntoKosaKata()
    {

        Vector2 endSizeCanvas = new(200, 125); // 300, 150
        endPositionTitle = new(-10, 7.1f); // 0,25
        endPositionSubtitle = new(0, 13); // 0, 26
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

           PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/kosakata.mp3", audioSource, () =>
                {
                    PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/scene5_5.mp3", audioSource);
                });
           FirstAnimation(time: 12000);
           checkIconImage.rectTransform.sizeDelta = new(0, 0);
           checkIconImage.rectTransform.DOSizeDelta(new Vector2(73, 73), 1f).SetEase(Ease.OutQuint);
           backgroundmodalButton.DOFade(1f, 1f).SetEase(Ease.OutQuint);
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
        endPositionTitle = new(-14, 12.3f); // 0,25
        endPositionSubtitle = new(0, 20); // 0, 26
        Vector3 endPositionCanvas = new(0, 20f, 3.3f);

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
        canvasRect.DOAnchorPos3D(endPositionCanvas, 1f).SetEase(Ease.OutBack);
        closeRectTransform.anchoredPosition = endPositionCloseButton;


        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
      {
          closeRectTransform.gameObject.SetActive(true);

          PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul5/scene5_7.mp3", audioSource);
          ThirdAnimation(time: 6000);
          checkIconImage.rectTransform.sizeDelta = new(0, 0);
          checkIconImage.rectTransform.DOSizeDelta(new Vector2(73, 73), 1f).SetEase(Ease.OutQuint);
          backgroundmodalButton.DOFade(1f, 1f).SetEase(Ease.OutQuint);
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



    private void ShowNextLessonButtonInRightModal()
    {
        nextButtonRightModalCanvasGroup.alpha = 0;
        nextButtonRightModalRectTransform.localScale = Vector3.zero;
        nextButtonRightModalCanvasGroup.gameObject.SetActive(true);
        nextButtonRightModalCanvasGroup.DOFade(1, 1).SetEase(Ease.OutQuint);
        nextButtonRightModalRectTransform.DOScale(new Vector3(0.3936928f, 0.3936928f, 0.3936928f), 1f).SetEase(Ease.OutQuint);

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
                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
                onComplete.Invoke();
            });
    }
    private void FinishScene()
    {

        GameManager.Instance.UpdateLevel(10);
        GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz4", delayToFadeOut: 3);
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
