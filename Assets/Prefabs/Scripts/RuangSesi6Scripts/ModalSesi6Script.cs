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

public class ModalSesi6Script : MonoBehaviour
{

    private enum RightModalStateButton

    {
        batchimPart1,
        batchimPart2,
        batchimPart3,
        batchimPart4,
        batchimPart5,
        batchimPart6,
        batchimPart7,
        finishStage
    }
    [SerializeField] Animator animator;
    private CancellationTokenSource animationCancellationToken;
    [SerializeField] private RectTransform previousRectTransform;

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

    private RightModalStateButton rightModalStateButton = RightModalStateButton.batchimPart1;



    [SerializeField] private CanvasGroup nextButtonRightModalCanvasGroup;

    private RectTransform nextButtonRightModalRectTransform;

    // [SerializeField] private RectTransform titleRect;
    [SerializeField] private TextMeshProUGUI titleTMP;

    [SerializeField] private TextMeshProUGUI subtitleTMP;
    [SerializeField] private TextMeshProUGUI tmpTextButton;
    [SerializeField] private RectTransform modalButton;

    [SerializeField] private Image backgroundModalButton;

    [SerializeField] private Image checkIconImage;


    [SerializeField] private GameObject textAnimationObject;

    [SerializeField] private HangulDrawerWithGuidence hangulDrawerWithGuidenceClass;

    [SerializeField] private List<HangulDrawerWithGuidence> listHangulDrawerWithGuidenceColors;
    [SerializeField] private AudioSource audioSource;
    // [SerializeField] private HanguelButtonGenerator hanguelButtonGenerator;


    // Batchim variable
    [SerializeField] private CanvasGroup canvasGroupBatchim;
    private RectTransform rectTransformBatchim;

    private Button gomButton;
    private Button bangButton;
    private bool isGomLearned;
    private bool isBangLearned;





    private List<HangulData> listHangulData = new List<HangulData>();
    private int currentListofListHangulDataIndex = 0;
    private GameManager gameManager;

    [SerializeField] private CanvasGroup leftModalCanvasGroup;
    private RectTransform leftModalRectTransform;


    Vector2 endPositionTitle = new(0, 0);
    Vector2 endPositionSubtitle = new(0, 0);

    [SerializeField] private KosakataGenerator kosakataGenerator;
    private RectTransform kosakataGeneratorRectTransform;


    bool canNextToBatchimPart1 = false;
    bool canFinishStage = false;


    List<string> indonesianTranslationsforBatchimPart1 = new List<string>
    {
        "Semangka",
        "Dapur",
        "Luar"
    };
    List<string> indonesianTranslationsforBatchimPart2 = new List<string>
    {
        "Mata",
        "Gunung"
    };
    List<string> indonesianTranslationsforBatchimPart3 = new List<string>
    {
        "Sendok",
        "Baju",
        "Ada",
        "Siang",
        "Bunga",
        "Ladang",
        "Putih"
    };
    List<string> indonesianTranslationsforBatchimPart4 = new List<string>
    {
        "Bulan",
        "Kuda"
    };
    List<string> indonesianTranslationsforBatchimPart5 = new List<string>
    {
        "Tiga",
        "Beruang"
    };
    List<string> indonesianTranslationsforBatchimPart6 = new List<string>
    {
        "Nasi",
        "Daun"
    };
    List<string> indonesianTranslationsforBatchimPart7 = new List<string>
    {
        "Kamar",
        "Bola"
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
        // List<string> fourthGameData = new() { "ㅐ", "ㅒ", "ㅔ", "ㅖ", "ㅘ", "ㅙ", "ㅚ", "ㅝ", "ㅞ", "ㅟ", "ㅢ", "무지개", "베개", "얘기", "시계", "사과", "화가", "돼지", "교회", "더워요", "스웨터", "가위", "의자" };
        // List<string> fiveGameData = new() { "ㅊ", "ㅋ", "ㅌ", "ㅍ", "ㄲ", "ㄸ", "ㅃ", "ㅆ", "ㅉ", "티셔츠", "카메라", "토마토", "아파트", "포도", "토끼", "코끼리", "메뚜기", "뿌리", "아빠", "쓰레기", "찌개 " };
        // List<string> sixGameData = new() { "ㅊ", "ㅋ", "ㅌ", "ㅍ", "ㄲ", "ㄸ", "ㅃ", "ㅆ", "ㅉ", "bang", "gom", "수박", "부엌", "밖", "눈", "산", "숟가락", "옷", "있다", "낮", "꽃", "밭", "하얗다", "달", "말", "삼", "곰", "밥", "잎", "방", "공" };
        // List<string> totalAll = new(secondGameData);
        // totalAll.AddRange(thirdGameData);
        // totalAll.AddRange(fourthGameData);
        // totalAll.AddRange(fiveGameData);
        // totalAll.AddRange(sixGameData);
        // gameManager.SaveUserGameData("test", 13, 2232301, totalAll, true);
        // // gameManager.SaveUserGameData("test", 1, 0, new List<string> { "ㅑ", "ㅕ", "ㅛ", "ㅠ", "ㅁ", "ㅂ", "ㅅ", "ㅈ", "ㅎ", "부엌", "밖", }, true);
        // gameManager.LoadUserGameData(0);
    }


    void Awake()
    {
        //Mock Data
        // hanguelManager = gameObject.AddComponent<HanguelManager>();

        SetMockGameManagerAndUserData();
        SetupHanguelData();
        SetupRightModal();
        SetupLeftModal();

        SetupHanguelKonsonanComponentView();
        SetupHangeulKosakataGenerator();
        // SetupHanguelContinuousCombinationComponentView();

        SetupDataMainModal();
        setupBangAndGomStatus();
        SetupAlertExitToMenuGame();

    }
    async void Start()
    {
        await playFirstSound();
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

    public async Task playFirstSound()
    {
        await Task.Delay(1000);
        PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul6/konsonanAkhir.mp3", audioSource, () =>
           {
               PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul6/scene6_1.mp3", audioSource);
           });
        SecondAnimation(time: 8000);
    }

    private void setupBangAndGomStatus()
    {
        gomButton = canvasGroupBatchim.gameObject.transform.GetChild(0).GetChild(0).GetComponent<Button>();
        bangButton = canvasGroupBatchim.gameObject.transform.GetChild(1).GetChild(0).GetComponent<Button>();

        isGomLearned = GameManager.Instance.currentUserGameData.IsCharacterLearned("gom");
        isBangLearned = GameManager.Instance.currentUserGameData.IsCharacterLearned("bang");

        if (isGomLearned)
        {
            ColorBlock buttonCurrentColor = gomButton.colors;
            buttonCurrentColor.normalColor = new Color(0.33725f, 0.89019f, 0.30588f);
            buttonCurrentColor.selectedColor = new Color(0.33725f, 0.89019f, 0.30588f);
            gomButton.colors = buttonCurrentColor;
            // Get the Image component (the play icon)
            Image iconImage = gomButton.transform.GetChild(0).GetComponent<Image>();

            // Option 1: Change to a checkmark sprite
            iconImage.sprite = Resources.Load<Sprite>("Textures/checkwhite"); // Your checkmark sprite
        }

        if (isBangLearned)
        {
            ColorBlock buttonCurrentColor = bangButton.colors;
            buttonCurrentColor.normalColor = new Color(0.33725f, 0.89019f, 0.30588f);
            buttonCurrentColor.selectedColor = new Color(0.33725f, 0.89019f, 0.30588f);
            bangButton.colors = buttonCurrentColor;
            // Get the Image component (the play icon)
            Image iconImage = bangButton.transform.GetChild(0).GetComponent<Image>();

            // Option 1: Change to a checkmark sprite
            iconImage.sprite = Resources.Load<Sprite>("Textures/checkwhite"); // Your checkmark sprite
        }

        if (isBangLearned && isGomLearned)
        {
            ShowNextLessonButtonInRightModal();

        }



    }

    private void SetupHangeulKosakataGenerator()
    {
        kosakataGenerator.Setup(audioSource, hangulDrawerWithGuidenceClass);
        kosakataGenerator.checkAllHanguelsLearned = (resul) =>
       {
           ShowNextLessonButtonInRightModal();
       };
    }

    private void SetupHanguelData()
    {
        hanguelManager = GameManager.Instance.hanguelManager;
        hanguelManager.LoadHangulData("HangulJsonDatabaseSesiBatchim");
    }

    private void GetHangulDataSesi6()
    {
        hanguelManager.LoadHangulData("HangulJsonDatabaseSesi6");
    }
    private void SetupLeftModal()
    {
        leftModalRectTransform = leftModalCanvasGroup.GetComponent<RectTransform>();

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
             switch (rightModalStateButton)
             {
                 case RightModalStateButton.batchimPart1:
                     if (canNextToBatchimPart1)
                     {
                         previousRectTransform.gameObject.SetActive(true);

                         ShowLeftModal();
                         GetHangulDataSesi6();





                         canvasGroupBatchim.DOFade(0, 1f).SetEase(Ease.OutQuint);
                         rectTransformBatchim.DOScale(Vector3.zero, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
                         {
                             canvasGroupBatchim.gameObject.SetActive(false);
                         });
                         HideNextLessonButtonInRightModal();
                         for (int i = 0; i < listHangulDrawerWithGuidenceColors.Count; i++)
                         {
                             listHangulDrawerWithGuidenceColors[i].ClearAllStrokes();
                         }

                         listHangulData = hanguelManager.listHangulData.GetRange(0, 3);



                         SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart1, endPositionCloseButton: new Vector3(130, 72, -1), dialogSoundNumber: 3);

                         rightModalStateButton = RightModalStateButton.batchimPart2;
                     }
                     break;
                 case RightModalStateButton.batchimPart2:

                     rightModalStateButton = RightModalStateButton.batchimPart3;


                     listHangulData = hanguelManager.listHangulData.GetRange(3, 2);
                     HideNextLessonButtonInRightModal();
                     SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart2, endPositionCloseButton: new Vector3(130, 72, -1), dialogSoundNumber: 4);

                     break;
                 case RightModalStateButton.batchimPart3:
                     rightModalStateButton = RightModalStateButton.batchimPart4;

                     HideNextLessonButtonInRightModal();
                     listHangulData = hanguelManager.listHangulData.GetRange(5, 7);
                     SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart3, endPositionCloseButton: new Vector3(130, 138, -1), isBigViewNeeded: true, dialogSoundNumber: 5);

                     break;
                 case RightModalStateButton.batchimPart4:
                     rightModalStateButton = RightModalStateButton.batchimPart5;


                     listHangulData = hanguelManager.listHangulData.GetRange(12, 2);
                     HideNextLessonButtonInRightModal();
                     SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart4, endPositionCloseButton: new Vector3(130, 72, -1), dialogSoundNumber: 6);

                     break;
                 case RightModalStateButton.batchimPart5:
                     rightModalStateButton = RightModalStateButton.batchimPart6;


                     listHangulData = hanguelManager.listHangulData.GetRange(14, 2);
                     HideNextLessonButtonInRightModal();
                     SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart5, endPositionCloseButton: new Vector3(130, 72, -1), dialogSoundNumber: 7);

                     break;
                 case RightModalStateButton.batchimPart6:
                     rightModalStateButton = RightModalStateButton.batchimPart7;


                     listHangulData = hanguelManager.listHangulData.GetRange(16, 2);
                     HideNextLessonButtonInRightModal();
                     SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart6, endPositionCloseButton: new Vector3(130, 72, -1), dialogSoundNumber: 8);

                     break;
                 case RightModalStateButton.batchimPart7:

                     rightModalStateButton = RightModalStateButton.finishStage;
                     listHangulData = hanguelManager.listHangulData.GetRange(18, 2);
                     HideNextLessonButtonInRightModal();
                     SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart7, endPositionCloseButton: new Vector3(130, 72, -1), dialogSoundNumber: 9);
                     break;
                 case RightModalStateButton.finishStage:
                     previousRectTransform.gameObject.SetActive(false);

                     HideBackgroundHangeul();
                     HideNextLessonButtonInRightModal();
                     HideRightModal();
                     BackToInitialView();
                     HideLeftModal();
                     currentListofListHangulDataIndex += 1;

                     break;

             }

         });
    }

    private void SetupRightModalKonsonan()
    {
        titleRightModal.text = "Perhatian!!";
        subtitleRightModal.text = "Teman-teman silahkan mengerjakan tiap-tiap bagian pembelajaran dengan baik dan benar, jika sudah selesai maka akan muncul tombol di bawah ini. Silahkan tekan tombol untuk masuk ke bagian selanjutnya.";
        imageRightModal.gameObject.SetActive(false);
    }

    private void SetupRightModalKosakata()
    {
        titleRightModal.text = "Perhatian!!";
        subtitleRightModal.text = "Kamu dapat menggunakan Blackboard di meja untuk  sambil belajar menulis";
        imageRightModal.gameObject.SetActive(true);
        HideNextLessonButtonInRightModal();
    }


    private void SetupHanguelKonsonanComponentView()
    {
        // hanguelButtonGenerator.Setup(audioSource, hangulDrawerWithGuidenceClass);
        // listHangulData = hanguelManager.listHangulData.GetRange(0, 5);
        // hanguelButtonGenerator.buttonsPerRow = listHangulData.Count;
        // hanguelButtonGenerator.spacing = 5f;
        // hanguelButtonGenerator.checkAllHanguelsLearned = (isAllLearned) =>
        // {
        //     rightModalStateButton = RightModalStateButton.konsonanPart2;
        //     // ShowNextLessonButtonInRightModal();
        // };
        // hanguelButtonGenerator.GenerateButtons(listHangulData);
    }


    private void SetupHanguelKonsonanPart2ComponentView()
    {
        // listHangulData = hanguelManager.listHangulData.GetRange(5, 4);
        // hanguelButtonGenerator.buttonsPerRow = listHangulData.Count;
        // hanguelButtonGenerator.spacing = 5f;
        // hanguelButtonGenerator.checkAllHanguelsLearned = (isAllLearned) =>
        // {
        //     isAllKonsonanLearned = true;
        //     checkShowNextLessonKombinasiInRightModal();
        //     rightModalStateButton = RightModalStateButton.kosakata;
        // };
        // hanguelButtonGenerator.GenerateButtons(listHangulData);
        // SetupRightModalKonsonan();

    }




    private void SetupDataMainModal()
    {
        rectTransformBatchim = canvasGroupBatchim.GetComponent<RectTransform>();
    }
    private void BackToInitialView()
    {

        Vector2 endSizeCanvas = new(170, 130); // 150, 100
        Vector2 endPositionCanvas = new(0, 2); // 0, 2
        endPositionTitle = new(0, 15); // 0,0
        endPositionSubtitle = new(0, 17f); // 4.7

        Vector2 endSizeSubtitle = new(180, 50); // 170, 50
        Vector3 endPositionRightModal = new(2.5f, 3.11f, 3.46f);
        Vector3 endPositionButtonModal = new(-0.6f, -43.4f, 0);
        kosakataGenerator.OnHideGameObject();
        canvasRect.anchoredPosition = new Vector2(0, 72f);
        canvasRect.anchorMin = new Vector2(0.5f, 0.5f);
        canvasRect.anchorMax = new Vector2(0.5f, 0.5f);
        canvasRect.pivot = new Vector2(0.5f, 0.5f);
        titleTMP.gameObject.SetActive(false);
        subtitleTMP.alpha = 0;
        titleTMP.rectTransform.anchoredPosition = endPositionTitle;
        subtitleTMP.rectTransform.anchoredPosition = endPositionSubtitle;
        subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
        subtitleTMP.alignment = TextAlignmentOptions.Center;
        Vector3 endPositionCloseButton = new(68, 50, -1);
        closeRectTransform.gameObject.SetActive(false);
        tmpTextButton.text = "Selesai";
        modalButton.anchoredPosition = endPositionButtonModal;
        modalButton.gameObject.SetActive(true);
        modalButton.transform.GetChild(0).GetComponent<RectTransform>().sizeDelta = new(110, 60);
        modalButton.localScale = Vector3.zero;

        canvasRect.DOSizeDelta(endSizeCanvas, 2f).SetEase(Ease.OutBack);
        closeRectTransform.anchoredPosition = endPositionCloseButton;

        canvasRect.DOAnchorPos(endPositionCanvas, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
       {
           closeRectTransform.gameObject.SetActive(true);

           PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul6/scene6_10.mp3", audioSource, (() =>
                        {
                            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul6/kamsahamida.mp3", audioSource);

                        }));
           titleTMP.gameObject.SetActive(true);
           subtitleTMP.alpha = 1;

           textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
           textAnimationScript.OnNextAnimation();
           modalButton.DOScale(new Vector3(0.3937f, 0.3937f, 0.3937f), 0.5f).SetEase(Ease.OutCirc);
           tmpTextButton.alpha = 1;

       });

    }

    public void OnStartCourse()
    {

        if (currentListofListHangulDataIndex == 0)
        {
            Vector2 endSizeCanvas = new(300, 150); // 150, 100
            Vector2 endPositionCanvas = new(0, 56); // 0, 2
            endPositionTitle = new(0, 25); // 0,0
            endPositionSubtitle = new(0, 27); // 0,5
            Vector2 endSizeSubtitle = new(295, 50); // 170, 50
            Vector3 endPositionRightModal = new(3.89f, 2.99f, 2.97f);
            Vector3 endPositionCloseButton = new(130, 56, -1);


            canvasGroupBatchim.gameObject.SetActive(true);
            rectTransformBatchim.localScale = Vector3.zero;
            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {

                closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint).OnComplete(() =>
                {
                    ShowBackgroundHangeul();

                });

                SetupRightModalKonsonan();
                canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint).OnComplete(() =>
                {
                    canNextToBatchimPart1 = true;
                });
                PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul6/scene6_2.mp3", audioSource);
                FirstAnimation(time: 6000);
                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
                subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
                textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
                textAnimationScript.OnNextAnimation();
                // hanguelButtonGenerator.OnShowGameObject();
                rightModalRect.DOAnchorPos3D(endPositionRightModal, 2f).SetEase(Ease.OutQuint);
                ShowRightModal();
                canvasGroupBatchim.DOFade(1, 2).SetEase(Ease.OutQuint);
                rectTransformBatchim.DOScale(new Vector3(1, 1, 1), 2f).SetEase(Ease.OutQuint);



            });

            Color targetColor = tmpTextButton.color;
            backgroundModalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    modalButton.gameObject.SetActive(false);
                });




        }
        else if (currentListofListHangulDataIndex == 1)
        {
            FinishScene();
        }



    }


    public void PreviousStep()
    {
        if (rightModalStateButton == RightModalStateButton.batchimPart2)
        {
            previousRectTransform.gameObject.SetActive(false);
            HideLeftModal();
            canvasGroupBatchim.gameObject.SetActive(true);
            canvasGroupBatchim.DOFade(1, 2f).SetEase(Ease.OutQuint);
            rectTransformBatchim.DOScale(new Vector3(1, 1, 1), 2f).SetEase(Ease.OutQuint);
            ShowNextLessonButtonInRightModal();
            textAnimationScript.OnPreviousAnimation();
            kosakataGenerator.OnHideGameObject();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/Modul6/scene6_2.mp3", audioSource);
            FirstAnimation(time: 6000);
            rightModalStateButton = RightModalStateButton.batchimPart1;
        }
        else if (rightModalStateButton == RightModalStateButton.batchimPart3)
        {
            listHangulData = hanguelManager.listHangulData.GetRange(0, 3);
            SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart1, endPositionCloseButton: new Vector3(130, 72, -1), isOnNextTextAnimation: false, dialogSoundNumber: 3);
            rightModalStateButton = RightModalStateButton.batchimPart2;
            textAnimationScript.OnPreviousAnimation();

        }
        else if (rightModalStateButton == RightModalStateButton.batchimPart4)
        {
            listHangulData = hanguelManager.listHangulData.GetRange(3, 2);
            SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart2, endPositionCloseButton: new Vector3(130, 72, -1), dialogSoundNumber: 4, isOnNextTextAnimation: false);
            rightModalStateButton = RightModalStateButton.batchimPart3;

            textAnimationScript.OnPreviousAnimation();

        }
        else if (rightModalStateButton == RightModalStateButton.batchimPart5)
        {
            listHangulData = hanguelManager.listHangulData.GetRange(5, 7);
            SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart3, endPositionCloseButton: new Vector3(130, 138, -1), isBigViewNeeded: true, dialogSoundNumber: 5, isOnNextTextAnimation: false);
            rightModalStateButton = RightModalStateButton.batchimPart4;

            textAnimationScript.OnPreviousAnimation();

        }
        else if (rightModalStateButton == RightModalStateButton.batchimPart6)
        {
            rightModalStateButton = RightModalStateButton.batchimPart5;
            listHangulData = hanguelManager.listHangulData.GetRange(12, 2);
            SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart4, endPositionCloseButton: new Vector3(130, 72, -1), dialogSoundNumber: 6, isOnNextTextAnimation: false);


            textAnimationScript.OnPreviousAnimation();

        }
        else if (rightModalStateButton == RightModalStateButton.batchimPart7)
        {
            rightModalStateButton = RightModalStateButton.batchimPart6;
            listHangulData = hanguelManager.listHangulData.GetRange(14, 2);
            SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart5, endPositionCloseButton: new Vector3(130, 72, -1), dialogSoundNumber: 7, isOnNextTextAnimation: false);

            textAnimationScript.OnPreviousAnimation();

        }
        else if (rightModalStateButton == RightModalStateButton.finishStage)
        {
            rightModalStateButton = RightModalStateButton.batchimPart7;
            listHangulData = hanguelManager.listHangulData.GetRange(16, 2);
            SetupBatchimView(indonesianTranslation: indonesianTranslationsforBatchimPart7, endPositionCloseButton: new Vector3(130, 72, -1), dialogSoundNumber: 8, isOnNextTextAnimation: false);

            textAnimationScript.OnPreviousAnimation();
        }
    }

    private void SetupBatchimView(List<String> indonesianTranslation, int dialogSoundNumber, Vector3 endPositionCloseButton, bool isBigViewNeeded = false, bool isOnNextTextAnimation = true)
    {
        Vector2 endSizeCanvas;
        Vector3 endPositionKosakataGenerator;

        if (isBigViewNeeded)
        {
            endSizeCanvas = new(300, 320); // 300, 150
            endPositionTitle = new(0, 110); // 0,25
            endPositionSubtitle = new(0, 110); // 0, 26
            endPositionKosakataGenerator = new(0, -14, 0); // 0, 26
        }
        else
        {
            endSizeCanvas = new(300, 180); // 300, 150
            endPositionTitle = new(0, 40); // 0,25
            endPositionSubtitle = new(0, 44); // 0, 26
            endPositionKosakataGenerator = new(0, -25, 0); // 0, 26
        }


        canvasRect.anchoredPosition = new Vector2(0, -19f);
        canvasRect.anchorMin = new Vector2(0.5f, 0f);
        canvasRect.anchorMax = new Vector2(0.5f, 0f);
        canvasRect.pivot = new Vector2(0.5f, 0f);
        kosakataGenerator.OnHideGameObject();

        previousRectTransform.DOAnchorPos3D(new Vector3(-117, endPositionTitle.y + 33, -1), 1).SetEase(Ease.OutQuint);
        titleTMP.rectTransform.anchoredPosition = endPositionTitle;
        subtitleTMP.rectTransform.anchoredPosition = endPositionSubtitle;


        closeRectTransform.DOAnchorPos(endPositionCloseButton, 1).SetEase(Ease.OutQuint);
        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            switch (dialogSoundNumber)
            {
                case 3:
                    ThirdAnimation(time: 19000);
                    break;
                case 4:
                    SecondAnimation(time: 6000);
                    break;
                case 5:
                    ThirdAnimation(time: 6000);
                    break;
                case 6:
                    FirstAnimation(time: 6000);
                    break;
                case 7:
                    ThirdAnimation(time: 6000);
                    break;
                case 8:
                    SecondAnimation(time: 7000);
                    break;
                case 9:
                    ThirdAnimation(8000);
                    break;
                default:
                    break;

            }
            PlaySoundHanguel.Instance.PlaySoundFromPath($"Hanguel/ModulSounds/Modul6/scene6_{dialogSoundNumber}.mp3", audioSource);

            if (isOnNextTextAnimation) textAnimationScript.OnNextAnimation();
            SetupHanguelKosakataComponentView(indonesianTranslation, endPositionKosakataGenerator);
        });
    }






    private void SetupHanguelKosakataComponentView(List<String> indonesianTranslationsforKosakata, Vector3 endPositionKosaKata)
    {
        kosakataGeneratorRectTransform = kosakataGenerator.GetComponent<RectTransform>();
        kosakataGeneratorRectTransform.anchoredPosition3D = endPositionKosaKata;
        kosakataGenerator.buttonsPerRow = 3;
        kosakataGenerator.spacing = new Vector2(20, 10);
        kosakataGenerator.cellSize = new Vector2(63, 73);
        kosakataGenerator.GenerateHangulPrefabs(listHangulData, indonesianTranslationsforKosakata);
        kosakataGenerator.OnShowGameObject();
    }




    private void HideNextLessonButtonInRightModal(Action onComplete = null)
    {
        nextButtonRightModalCanvasGroup.gameObject.SetActive(false);
        nextButtonRightModalRectTransform.DOScale(new Vector3(0, 0, 0), 1f).SetEase(Ease.OutQuint);
        nextButtonRightModalCanvasGroup.DOFade(0, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            onComplete();
        });
        nextButtonRightModalCanvasGroup.gameObject.SetActive(false);
    }

    private void ShowNextLessonButtonInRightModal()
    {
        nextButtonRightModalCanvasGroup.alpha = 0;
        nextButtonRightModalRectTransform.localScale = Vector3.zero;
        nextButtonRightModalCanvasGroup.gameObject.SetActive(true);
        nextButtonRightModalCanvasGroup.DOFade(1, 1).SetEase(Ease.OutQuint);
        nextButtonRightModalRectTransform.DOScale(new Vector3(0.3936928f, 0.3936928f, 0.3936928f), 1f).SetEase(Ease.OutQuint);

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
        Vector3 endPositionLeftModal = new(-3.81f, 2.85f, 2.88f);
        leftModalCanvasGroup.gameObject.SetActive(true);
        leftModalCanvasGroup.alpha = 0f;
        leftModalCanvasGroup.DOFade(1, 0.3f).SetEase(Ease.InSine);
        leftModalRectTransform.DOAnchorPos3D(endPositionLeftModal, 1f).SetEase(Ease.OutQuint);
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



    public void playGom()
    {
        for (int i = 0; i < listHangulDrawerWithGuidenceColors.Count; i++)
        {
            listHangulDrawerWithGuidenceColors[i].ClearAllStrokes();
        }
        List<HangulData> gomHangulData = hanguelManager.listHangulData.GetRange(0, 3);

        PlaySoundHanguel.Instance.PlaySoundFromPath(gomHangulData[0].soundPath, audioSource, () =>
        {
            listHangulDrawerWithGuidenceColors[1].PlayHanguel(gomHangulData[0].strokes, () =>
             {
                 listHangulDrawerWithGuidenceColors[3].PlayHanguel(gomHangulData[1].strokes, () =>
                 {
                     listHangulDrawerWithGuidenceColors[0].PlayHanguel(gomHangulData[2].strokes, () =>
                            {
                                if (!isGomLearned)
                                {
                                    GameManager.Instance.CompleteLesson("gom");
                                    ColorBlock buttonCurrentColor = gomButton.colors;
                                    buttonCurrentColor.normalColor = new Color(0.33725f, 0.89019f, 0.30588f);
                                    buttonCurrentColor.selectedColor = new Color(0.33725f, 0.89019f, 0.30588f);
                                    gomButton.colors = buttonCurrentColor;
                                    // Get the Image component (the play icon)
                                    Image iconImage = gomButton.transform.GetChild(0).GetComponent<Image>();

                                    // Option 1: Change to a checkmark sprite
                                    iconImage.sprite = Resources.Load<Sprite>("Textures/checkwhite"); // Your checkmark sprite
                                    PlaySoundHanguel.Instance.PlaySoundFromPath("Resources/Hanguel/Sounds/collectCoinSound.wav", audioSource);
                                    isGomLearned = true;
                                    checkBangAndGom();

                                }
                            });
                 });
             });
        });


    }

    public void PlayBang()
    {
        for (int i = 0; i < listHangulDrawerWithGuidenceColors.Count; i++)
        {
            listHangulDrawerWithGuidenceColors[i].ClearAllStrokes();
        }

        List<HangulData> bangHangulData = hanguelManager.listHangulData.GetRange(3, 3);
        PlaySoundHanguel.Instance.PlaySoundFromPath(bangHangulData[0].soundPath, audioSource, () =>
        {
            listHangulDrawerWithGuidenceColors[1].PlayHanguel(bangHangulData[0].strokes, () =>
             {
                 listHangulDrawerWithGuidenceColors[2].PlayHanguel(bangHangulData[1].strokes, () =>
                 {
                     listHangulDrawerWithGuidenceColors[0].PlayHanguel(bangHangulData[2].strokes, () =>
                            {
                                if (!isBangLearned)
                                {
                                    GameManager.Instance.CompleteLesson("bang");
                                    ColorBlock buttonCurrentColor = bangButton.colors;
                                    buttonCurrentColor.normalColor = new Color(0.33725f, 0.89019f, 0.30588f);
                                    buttonCurrentColor.selectedColor = new Color(0.33725f, 0.89019f, 0.30588f);
                                    bangButton.colors = buttonCurrentColor;
                                    // Get the Image component (the play icon)
                                    Image iconImage = bangButton.transform.GetChild(0).GetComponent<Image>();

                                    // Option 1: Change to a checkmark sprite
                                    iconImage.sprite = Resources.Load<Sprite>("Textures/checkwhite"); // Your checkmark sprite
                                    PlaySoundHanguel.Instance.PlaySoundFromPath("Resources/Hanguel/Sounds/collectCoinSound.wav", audioSource);
                                    isBangLearned = true;
                                    checkBangAndGom();
                                }
                            });
                 });
             });
        });
    }

    private void checkBangAndGom()
    {
        if (isBangLearned && isGomLearned)
        {
            ShowNextLessonButtonInRightModal();

        }
    }

    private void FinishScene()
    {

        GameManager.Instance.UpdateLevel(12);
        GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz5", delayToFadeOut: 3);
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
