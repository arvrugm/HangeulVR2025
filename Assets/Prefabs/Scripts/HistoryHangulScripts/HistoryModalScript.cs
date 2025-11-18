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

public class HistoryModalScript : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] private RectTransform closeRectTransform;
    [SerializeField] private GameObject alertExitToMenuCanvasGameOject;


    private CanvasGroup canvasGroupAlertModal;
    private RectTransform rectTransformAlertModal;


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

    [SerializeField] private AnimateText animateText;

    [SerializeField] private Image SejongKingImage;
    [SerializeField] private Image konsonanHanguelImage;
    [SerializeField] private Image vokalHanguelImage;

    [SerializeField] private GameObject previousButton;

    private CancellationTokenSource animationCancellationToken;


    private int indexText = 0;

    private int previousIndexText = 0;

    private bool isAllowToPressNextPreviousButton = true;


    void Awake()
    {
        hanjaExampleImageCanvasGroup = hanjaExampleImage.GetComponent<CanvasGroup>();
        buttonGameObjectRectTransform = buttonGameObject.GetComponent<RectTransform>();
        buttonModal = buttonGameObject.gameObject.GetComponentInChildren<Button>();
        buttonModalRectTransform = buttonModal.GetComponent<RectTransform>();
        buttonText = buttonModal.gameObject.GetComponentInChildren<TextMeshProUGUI>();
        SetupAlertExitToMenuGame();
    }







    private float durationCanvas = 1f;
    private readonly Ease easeType = Ease.OutBack;
    void Start()
    {
        PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/sejarahHangeul.mp3", audioSource, () =>
           {
               PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history1.mp3", audioSource);
           });
        FirstAnimation(time: 6000);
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
        rectTransformAlertModal.DOScale(new Vector3(1, 1, 1), 1f).SetEase(Ease.OutQuint);
    }

    // Update is called once per frame


    public void StartTheAnimationSejongKing()
    {
        if (!isAllowToPressNextPreviousButton)
        {
            return;
        }
        if (indexText == 0)
        {
            ThirdAnimation();
            OnStartAnimationSejongKing();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history2.mp3", audioSource);

        }

        if (indexText == 1)
        {
            SecondAnimation(time: 3000);
            previousButton.gameObject.SetActive(true);
            OnShowHanjaImageExample();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history3.mp3", audioSource);
        }

        if (indexText == 2)
        {
            FirstAnimation();
            OnHideHanjaImageExample();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history4.mp3", audioSource);
        }

        if (indexText == 3)
        {
            ThirdAnimation(time: 18000);
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history5.mp3", audioSource);
        }

        if (indexText == 4)
        {
            SecondAnimation(time: 8000);
            OnHideSejongKingImage();
            OnShowKonsonanHanguelImage();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history6.mp3", audioSource);
        }

        if (indexText == 5)
        {
            FirstAnimation(time: 7000);

            OnHideKonsonanHanguelImage();
            OnShowVokalHanguelImage();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history7.mp3", audioSource);
        }

        if (indexText == 6)
        {
            SecondAnimation(time: 5000);
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history8.mp3", audioSource);

        }



        if (indexText == 7)
        {
            previousButton.gameObject.SetActive(false);
            ThirdAnimation();
            OnHideVokalHanguelImage();
            LastSectionText();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history9.mp3", audioSource);

        }

        if (indexText == 8)
        {
            FinishScene();


        }
        animateText.OnNextAnimation();
        previousIndexText = indexText;

        indexText += 1;



    }


    public void DecrementIndex()
    {
        if (!isAllowToPressNextPreviousButton)
        {
            return;
        }
        indexText = previousIndexText;
        previousIndexText--;


        Debug.Log("Current Index Text: " + previousIndexText);

        if (previousIndexText == 0)
        {
            previousButton.gameObject.SetActive(false);

            OnStartAnimationSejongKing();
            OnHideHanjaImageExample();
            ThirdAnimation();

            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history2.mp3", audioSource);

        }

        if (previousIndexText == 1)
        {
            SecondAnimation(time: 3000);

            OnShowHanjaImageExample();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history3.mp3", audioSource);
        }

        if (previousIndexText == 2)
        {
            FirstAnimation();

            OnHideHanjaImageExample();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history4.mp3", audioSource);
        }

        if (previousIndexText == 3)
        {
            ThirdAnimation(time: 18000);

            OnStartSejongKingAgain();
            OnHideKonsonanHanguelImage();

            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history5.mp3", audioSource);
        }

        if (previousIndexText == 4)
        {
            SecondAnimation(time: 8000);

            OnHideVokalHanguelImage();
            OnShowKonsonanHanguelImage();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history6.mp3", audioSource);
        }

        if (previousIndexText == 5)
        {
            FirstAnimation(time: 7000);

            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history7.mp3", audioSource);
        }

        if (previousIndexText == 6)
        {
            SecondAnimation(time: 5000);

            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history8.mp3", audioSource);

        }



        if (previousIndexText == 7)
        {

            LastSectionText();

            OnHideVokalHanguelImage();
            LastSectionText();
            PlaySoundHanguel.Instance.PlaySoundFromPath("Hanguel/ModulSounds/HistoryScene/history9.mp3", audioSource);

        }
        animateText.OnPreviousAnimation();




    }

    private void OnStartSejongKingAgain()
    {
        SejongKingImage.DOFade(0, 0);
        SejongKingImage.gameObject.SetActive(true);
        SejongKingImage.DOFade(1, 1.5f).SetEase(Ease.OutQuint);

    }

    private void OnStartAnimationSejongKing()
    {
        Vector2 endSizeCanvas = new(260, 100); // 150, 100
        Vector2 endPositionTitle = new(-40, 0); // 0,0
        Vector2 endPositionSubtitle = new(-10, 4.7f); // 21.9f, 4.7f
        Vector2 endPositionButton = new(108.4f, -35); // 51.4f, -35 


        Vector2 endPositionSejongKingImage = new(60, 0); // 0,0
        Vector3 endPositionCloseButton = new(110, 32, -1);



        // Animate to end size
        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(easeType);
        titleRect.DOAnchorPos(endPositionTitle, 3f).SetEase(Ease.OutQuint);
        subtitleRect.DOAnchorPos(endPositionSubtitle, 1.5f)
        .SetEase(Ease.OutQuint).OnComplete(() =>
        {
            SejongKingImage.DOFade(1f, 1.5f).SetEase(Ease.OutQuint);
        });
        closeRectTransform.DOAnchorPos(endPositionCloseButton, 3f).SetEase(Ease.OutQuint);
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
        isAllowToPressNextPreviousButton = false;

        hanjaExampleImageCanvasGroup.DOFade(0, 2f).SetEase(Ease.OutQuint);
        hanjaExampleImage.rectTransform.DOScale(Vector3.zero, 2f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            isAllowToPressNextPreviousButton = true;

            hanjaExampleImage.gameObject.SetActive(false);
        });
    }

    private void OnHideSejongKingImage()
    {
        isAllowToPressNextPreviousButton = false;

        SejongKingImage.DOFade(0f, .5f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            isAllowToPressNextPreviousButton = true;

            SejongKingImage.gameObject.SetActive(false);
        });
    }
    private void OnShowKonsonanHanguelImage()
    {
        konsonanHanguelImage.gameObject.SetActive(true);

        Vector2 endPositionKonsonanHanguelImage = new(60f, 0); // 0,0
        konsonanHanguelImage.DOFade(1f, 1.5f).SetEase(Ease.OutQuint);
        konsonanHanguelImage.rectTransform.DOAnchorPos(endPositionKonsonanHanguelImage, 3f).SetEase(Ease.OutQuint);
    }

    private void OnHideKonsonanHanguelImage()
    {
        isAllowToPressNextPreviousButton = false;


        konsonanHanguelImage.DOFade(0f, .5f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            isAllowToPressNextPreviousButton = true;

            konsonanHanguelImage.gameObject.SetActive(false);
        });
    }
    private void OnShowVokalHanguelImage()
    {
        vokalHanguelImage.gameObject.SetActive(true);

        Vector2 endPositionvokalHanguelImage = new(60.1f, 0); // 0,0
        vokalHanguelImage.DOFade(1f, 1.5f).SetEase(Ease.OutQuint);
        vokalHanguelImage.rectTransform.DOAnchorPos(endPositionvokalHanguelImage, 3f).SetEase(Ease.OutQuint);
    }

    private void OnHideVokalHanguelImage()
    {
        isAllowToPressNextPreviousButton = false;

        vokalHanguelImage.DOFade(0f, .5f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            isAllowToPressNextPreviousButton = true;

            vokalHanguelImage.gameObject.SetActive(false);
        });
    }

    private void LastSectionText()
    {
        Vector2 endSizeCanvas = new(150, 100); // 150, 100
        Vector2 endPositionTitle = new(-10, 0); // 0,0
        Vector2 endPositionSubtitle = new(21.9f, 4.7f); // 21.9f, 4.7f
        Vector2 endPositionButton = new(0, -35);
        Vector2 endSizeButton = new(150, 47);
        Vector2 endSizeButtonGameObject = new(180, 85);
        Vector3 endPositionCloseButton = new(63, 32, -1);



        //size 150 47 button
        // end position next button 0 -35
        //  next button size 180 85

        // Animate to end size
        canvasRect.DOSizeDelta(endSizeCanvas, 2f).SetEase(easeType);
        closeRectTransform.DOAnchorPos(endPositionCloseButton, 1f).SetEase(Ease.OutQuint);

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
        GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz", delayToFadeOut: 3);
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
