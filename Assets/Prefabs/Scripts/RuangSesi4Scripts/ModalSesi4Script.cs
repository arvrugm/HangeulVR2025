using System;
using System.Collections;
using System.Collections.Generic;
using BitWave_Labs.AnimatedTextReveal;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModalSesi4Script : MonoBehaviour
{
    private enum RightModalStateButton

    {
        vowelPart1,
        vowelPart2,

        kosakata,
        finishStage
    }

    [SerializeField] private RectTransform canvasRect;
    // [SerializeField] private RectTransform rightModalRect;

    // [SerializeField] GameObject playButtonsVowel;

    [SerializeField] private CanvasGroup rightModalCanvasGroup;
    private RectTransform rightModalRect;
    private TextMeshProUGUI titleRightModal;
    private TextMeshProUGUI subtitleRightModal;
    private Image imageRightModal;
    private Button buttonRightModal;
    private bool isReadyToShowRightModal = false;
    private bool isAllKonsonanLearned = false;
    [SerializeField] private Transform spawnPoint;

    private RightModalStateButton rightModalStateButton = RightModalStateButton.vowelPart1;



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
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private HanguelButtonGenerator hanguelButtonGenerator;
    private RectTransform hanguelButtonGeneratorRectTransform;
    [SerializeField] private CanvasGroup canvasGroupKV;
    private RectTransform rectTransformKV;


    private List<HangulData> listHangulData = new List<HangulData>();
    private int currentListofListHangulDataIndex = 0;
    private List<Button> listVowelButtons = new List<Button>();
    private GameManager gameManager;

    [SerializeField] private CanvasGroup leftModalCanvasGroup;
    private RectTransform leftModalRectTransform;

    public GameObject fadeCanvas;
    public CanvasGroup fadeCanvasGroup;

    Vector2 endPositionTitle = new(0, 0);
    Vector2 endPositionSubtitle = new(0, 0);

    [SerializeField] private KosakataGenerator kosakataGenerator;
    private RectTransform kosakataGeneratorRectTransform;


    List<string> indonesianTranslationsforKosakata = new List<string>
    {
        "Pelangi",
        "Bantal",
        "Cerita",
        "Jam",
        "Apel",
        "Pelukis",
        "Babi",
        "Gereja",
        "Panas",
        "Sweter",
        "Gunting",
        "Kursi"
    };



    private HanguelManager hanguelManager;




    private AnimateText textAnimationScript;


    private void SetMockGameManagerAndUserData()
    {

        gameManager = gameObject.AddComponent<GameManager>();
        gameManager.fadeCanvasGameObject = fadeCanvas;
        gameManager.fadeCanvasCanvasGroup = fadeCanvasGroup;
        gameManager.currentSelectedSlotGame = 0;
        // gameManager.SaveUserGameData("test", 1, 0, new List<string> { "ㅑ", "ㅕ", "ㅛ", "ㅠ", "ㅁ", "ㅂ", "ㅅ", "ㅈ", "ㅎ" }, true);
        gameManager.SaveUserGameData("test", 1, 0, new List<string> { "ㅐ", "ㅒ", "ㅔ", "ㅖ", "ㅘ", "ㅙ", "ㅚ", "ㅝ", "ㅞ", "ㅟ", "ㅢ" }, true);

        gameManager.LoadUserGameData(0);
    }


    void Awake()
    {
        //Mock Data
        // hanguelManager = gameObject.AddComponent<HanguelManager>();

        SetMockGameManagerAndUserData();
        SetupHanguelData();
        SetupRightModal();
        SetupLeftModal();

        SetupHanguelDoubleVowelComponentView();
        // SetupHanguelContinuousCombinationComponentView();

        SetupDataMainModal();

    }

    private void SetupHanguelData()
    {
        hanguelManager = GameManager.Instance.hanguelManager;
        hanguelManager.LoadHangulData("HangulJsonDatabaseSesi4");
        hanguelButtonGeneratorRectTransform = hanguelButtonGenerator.GetComponent<RectTransform>();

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
             switch (rightModalStateButton)
             {
                 case RightModalStateButton.vowelPart2:
                     NextLessonIntoVowelPart2();
                     hanguelButtonGenerator.ClearExistingButtons();
                     SetupHanguelVowelPart2ComponentView();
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
                     SetupHanguelKosakataComponentView();
                     NextLessonIntoKosaKata();
                     //  });
                     //  NextLessonIntoCombination();
                     //  HideRightModal();
                     //  hanguelButtonGenerator.ClearExistingButtons();
                     currentListofListHangulDataIndex += 1;
                     break;
             }

         });
    }

    private void SetupRightModalVowelGanda()
    {
        titleRightModal.text = "Selamat!!";
        subtitleRightModal.text = "Apakah teman-teman sudah bisa membaca dan tulis 11 vokal ganda Korea yang baru saja kita pelajari? Kalau sudah, mari kita belajar mengombinasikan konsonan dan vokal yang sudah kita pelajari. Silakan pindah ke ruang kombinasi kedua.";
        imageRightModal.gameObject.SetActive(false);
    }

    private void SetupRightModalKosakata()
    {
        titleRightModal.text = "Perhatian!!";
        subtitleRightModal.text = "Kamu dapat menggunakan Blackboard di meja untuk  sambil belajar menulis";
        imageRightModal.gameObject.SetActive(true);
        HideNextLessonButtonInRightModal();
    }

    private void HideNextLessonButtonInRightModal()
    {
        nextButtonRightModalCanvasGroup.gameObject.SetActive(false);
    }

    private void SetupHanguelDoubleVowelComponentView()
    {
        hanguelButtonGenerator.Setup(audioSource, hangulDrawerWithGuidenceClass);
        listHangulData = hanguelManager.listHangulData.GetRange(0, 6);
        hanguelButtonGenerator.buttonsPerRow = listHangulData.Count;
        hanguelButtonGenerator.spacing = 5f;
        hanguelButtonGenerator.checkAllHanguelsLearned = (isAllLearned) =>
        {
            rightModalStateButton = RightModalStateButton.vowelPart2;
            ShowNextLessonButtonInRightModal();
        };
        hanguelButtonGenerator.GenerateButtons(listHangulData);
    }


    private void SetupHanguelVowelPart2ComponentView()
    {
        listHangulData = hanguelManager.listHangulData.GetRange(6, 5);
        hanguelButtonGenerator.buttonsPerRow = listHangulData.Count;
        hanguelButtonGenerator.spacing = 5f;
        hanguelButtonGenerator.checkAllHanguelsLearned = (isAllLearned) =>
        {
            isAllKonsonanLearned = true;
            checkShowNextLessonKombinasiInRightModal();
            rightModalStateButton = RightModalStateButton.kosakata;
        };
        hanguelButtonGenerator.GenerateButtons(listHangulData);
        SetupRightModalVowelGanda();

    }




    private void SetupDataMainModal()
    {
        rectTransformKV = canvasGroupKV.GetComponent<RectTransform>();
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

            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint);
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
                    modalButton.gameObject.SetActive(false);
                });




        }
        else if (currentListofListHangulDataIndex == 1)
        {
            isReadyToShowRightModal = true;
            checkShowNextLessonKombinasiInRightModal();

            Vector2 endSizeCanvas = new(300, 150); // 200, 125
            endPositionTitle = new(26, 25); // 26, 8
            endPositionSubtitle = new(0, 28); // 0, 31
            Vector2 endSizeSubtitle = new(295, 50); // 200, 50
            checkIconImage.gameObject.SetActive(false);

            canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
           {
               titleTMP.text = "Konsonan";
               subtitleTMP.alignment = TextAlignmentOptions.TopLeft;
               titleTMP.rectTransform.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint);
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
                    modalButton.gameObject.SetActive(false);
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


            canvasRect.DOAnchorPos3D(endPositionCanvas, 1f).SetEase(Ease.OutBack);
            canvasRect.DOSizeDelta(endSizeCanvas, 1.1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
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
                    modalButton.gameObject.SetActive(false);
                });

        }

    }


    private void NextLessonIntoVowelPart2()
    {
        Vector2 endSizeCanvas = new(200, 125); // 300, 150
        endPositionTitle = new(26, 10); // 0,25
        endPositionSubtitle = new(0, 31); // 0, 26
        Vector2 endSizeSubtitle = new(200, 50); // 295, 50
        Vector2 endPositionButton = new(72.4f, -40); // 51.4f, -35 
        Vector3 initialPositionRightModal = new Vector3(2.5f, 3.11f, 3.46f);

        titleTMP.gameObject.SetActive(false);
        subtitleTMP.gameObject.SetActive(false);
        HideRightModal();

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

    private void SetupHanguelKosakataComponentView()
    {
        kosakataGenerator.Setup(audioSource, hangulDrawerWithGuidenceClass);
        hanguelManager.LoadHangulData("HangulJsonDatabaseSesi42");
        kosakataGeneratorRectTransform = kosakataGenerator.GetComponent<RectTransform>();
        kosakataGeneratorRectTransform.anchoredPosition3D = new Vector3(0, -8.7f, 0);
        kosakataGenerator.buttonsPerRow = 4;
        kosakataGenerator.spacing = new Vector2(20, 10);
        kosakataGenerator.cellSize = new Vector2(63, 73);
        listHangulData = hanguelManager.listHangulData.GetRange(0, 12);
        kosakataGenerator.GenerateHangulPrefabs(listHangulData, indonesianTranslationsforKosakata);
        kosakataGenerator.checkAllHanguelsLearned = (isAllLearned) =>
        {

            rightModalStateButton = RightModalStateButton.finishStage;
            ShowNextLessonButtonInRightModal();
        };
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

        checkIconImage.gameObject.SetActive(false);
        titleTMP.gameObject.SetActive(false);
        subtitleTMP.gameObject.SetActive(false);
        HideRightModal();


        titleTMP.text = "Kombinasi Suku Kata";
        titleTMP.rectTransform.anchoredPosition = endPositionTitle;
        subtitleTMP.rectTransform.anchoredPosition = endPositionSubtitle;
        subtitleTMP.rectTransform.sizeDelta = endSizeSubtitle;
        subtitleTMP.alignment = TextAlignmentOptions.Center;
        modalButton.anchoredPosition = endPositionButton;
        rightModalRect.anchoredPosition = initialPositionRightModal;

        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
       {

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
}
