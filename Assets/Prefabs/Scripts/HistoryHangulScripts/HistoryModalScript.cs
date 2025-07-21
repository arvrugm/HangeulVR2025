using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HistoryModalScript : MonoBehaviour
{
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private RectTransform titleRect;
    [SerializeField] private RectTransform subtitleRect;
    [SerializeField] private GameObject buttonGameObject;
    [SerializeField] private AudioSource audioSource;
    private RectTransform buttonGameObjectRectTransform;
    private Button buttonModal;
    private RectTransform buttonModalRectTransform;
    private TextMeshProUGUI buttonText;
    [SerializeField] private Image hanjaExampleImage;
    private CanvasGroup hanjaExampleImageCanvasGroup;

    [SerializeField] private Image SejongKingImage;
    [SerializeField] private Image konsonanHanguelImage;
    [SerializeField] private Image vokalHanguelImage;



    private int indexText = 0;


    void Awake()
    {
        hanjaExampleImageCanvasGroup = hanjaExampleImage.GetComponent<CanvasGroup>();
        buttonGameObjectRectTransform = buttonGameObject.GetComponent<RectTransform>();
        buttonModal = buttonGameObject.gameObject.GetComponentInChildren<Button>();
        buttonModalRectTransform = buttonModal.GetComponent<RectTransform>();
        buttonText = buttonModal.gameObject.GetComponentInChildren<TextMeshProUGUI>();
    }


    private float durationCanvas = 1f;
    private readonly Ease easeType = Ease.OutBack;
    void Start()
    {
        PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/sejarahHangeul.mp3", audioSource, () =>
           {
               PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history1.mp3", audioSource);
           });
    }

    // Update is called once per frame


    public void StartTheAnimationSejongKing()
    {
        if (indexText == 0)
        {
            OnStartAnimationSejongKing();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history2.mp3", audioSource);

        }

        if (indexText == 1)
        {
            OnShowHanjaImageExample();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history3.mp3", audioSource);
        }

        if (indexText == 2)
        {
            OnHideHanjaImageExample();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history4.mp3", audioSource);
        }

        if (indexText == 3)
        {

            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history5.mp3", audioSource);
        }

        if (indexText == 4)
        {
            OnHideSejongKingImage();
            OnShowKonsonanHanguelImage();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history6.mp3", audioSource);
        }

        if (indexText == 5)
        {
            OnHideKonsonanHanguelImage();
            OnShowVokalHanguelImage();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history7.mp3", audioSource);
        }

        if (indexText == 6)
        {
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history8.mp3", audioSource);

        }



        if (indexText == 7)
        {
            OnHideVokalHanguelImage();
            LastSectionText();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history9.mp3", audioSource);

        }

        if (indexText == 8)
        {
            FinishScene();


        }

        indexText += 1;



    }

    private void OnStartAnimationSejongKing()
    {
        Vector2 endSizeCanvas = new(250, 100); // 150, 100
        Vector2 endPositionTitle = new(-50, 0); // 0,0
        Vector2 endPositionSubtitle = new(-20, 4.7f); // 21.9f, 4.7f
        Vector2 endPositionButton = new(98.4f, -35); // 51.4f, -35 
        Vector2 endPositionSejongKingImage = new(50, 0); // 0,0


        // Animate to end size
        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(easeType);
        titleRect.DOAnchorPos(endPositionTitle, 3f).SetEase(Ease.OutQuint);
        subtitleRect.DOAnchorPos(endPositionSubtitle, 1.5f)
        .SetEase(Ease.OutQuint).OnComplete(() =>
        {
            SejongKingImage.DOFade(1f, 1.5f).SetEase(Ease.OutQuint);
        });
        buttonGameObjectRectTransform.DOAnchorPos(endPositionButton, 3f).SetEase(Ease.OutQuint);
        SejongKingImage.rectTransform.DOAnchorPos(endPositionSejongKingImage, 3f).SetEase(Ease.OutQuint);
        // SejongKingImage.DOFade(1f, 10f).SetEase(Ease.OutQuint);



    }

    private void OnShowHanjaImageExample()
    {
        hanjaExampleImageCanvasGroup.alpha = 0;
        hanjaExampleImage.rectTransform.localScale = Vector3.zero;
        hanjaExampleImage.gameObject.SetActive(true);
        hanjaExampleImageCanvasGroup.DOFade(1, 2f).SetEase(Ease.OutQuint);
        hanjaExampleImage.rectTransform.DOScale(new Vector3(0.36F, 0.36F, 0.36F), 2f).SetEase(Ease.OutQuint);
    }

    private void OnHideHanjaImageExample()
    {
        hanjaExampleImageCanvasGroup.DOFade(0, 2f).SetEase(Ease.OutQuint);
        hanjaExampleImage.rectTransform.DOScale(Vector3.zero, 2f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            hanjaExampleImage.gameObject.SetActive(false);
        });
    }

    private void OnHideSejongKingImage()
    {
        SejongKingImage.DOFade(0f, .5f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            SejongKingImage.gameObject.SetActive(false);
        });
    }
    private void OnShowKonsonanHanguelImage()
    {
        Vector2 endPositionKonsonanHanguelImage = new(55.2f, 0); // 0,0
        konsonanHanguelImage.DOFade(1f, 1.5f).SetEase(Ease.OutQuint);
        konsonanHanguelImage.rectTransform.DOAnchorPos(endPositionKonsonanHanguelImage, 3f).SetEase(Ease.OutQuint);
    }

    private void OnHideKonsonanHanguelImage()
    {
        konsonanHanguelImage.DOFade(0f, .5f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            konsonanHanguelImage.gameObject.SetActive(false);
        });
    }
    private void OnShowVokalHanguelImage()
    {

        Vector2 endPositionvokalHanguelImage = new(52.2f, 0); // 0,0
        vokalHanguelImage.DOFade(1f, 1.5f).SetEase(Ease.OutQuint);
        vokalHanguelImage.rectTransform.DOAnchorPos(endPositionvokalHanguelImage, 3f).SetEase(Ease.OutQuint);
    }

    private void OnHideVokalHanguelImage()
    {
        vokalHanguelImage.DOFade(0f, .5f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            vokalHanguelImage.gameObject.SetActive(false);
        });
    }

    private void LastSectionText()
    {
        Vector2 endSizeCanvas = new(150, 100); // 150, 100
        Vector2 endPositionTitle = new(0, 0); // 0,0
        Vector2 endPositionSubtitle = new(21.9f, 4.7f); // 21.9f, 4.7f
        Vector2 endPositionButton = new(0, -35);
        Vector2 endSizeButton = new(150, 47);
        Vector2 endSizeButtonGameObject = new(180, 85);


        //size 150 47 button
        // end position next button 0 -35
        //  next button size 180 85

        // Animate to end size
        canvasRect.DOSizeDelta(endSizeCanvas, 2f).SetEase(easeType);
        titleRect.DOAnchorPos(endPositionTitle, 1f).SetEase(Ease.OutQuint);
        subtitleRect.DOAnchorPos(endPositionSubtitle, 1f).SetEase(Ease.OutQuint);
        buttonGameObjectRectTransform.DOAnchorPos(endPositionButton, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            buttonModalRectTransform.DOSizeDelta(endSizeButton, 1f).SetEase(easeType);
            buttonGameObjectRectTransform.DOSizeDelta(endSizeButtonGameObject, 1f).SetEase(easeType);
            buttonText.text = "Masuk";
        });

    }

    private void FinishScene()
    {

        GameManager.Instance.UpdateLevel(2);
        GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz");
    }
}
