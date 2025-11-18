using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;


public class MenuModalScript : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject newGameGameobject;
    [SerializeField] private GameObject alertExitCanvasGameOject;
    private CanvasGroup canvasGroupAlertModal;
    private RectTransform rectTransformAlertModal;

    private NewGameScript newGameScript;
    private GameObject newGameButton;
    private CanvasGroup newGameButtonCanvasGroup;
    private RectTransform newGameButtonRectTransform;

    [SerializeField] private GameObject loadGameGameobject;
    private LoadGameScript loadGameScript;
    private GameObject loadButton;
    private CanvasGroup loadButtonCanvasGroup;
    private RectTransform loadButtonRectTransform;

    private GameObject settingsButton;
    private CanvasGroup settingsButtonCanvasGroup;
    private RectTransform settingsButtonRectTransform;

    private GameObject exitButton;
    private CanvasGroup exitButtonCanvasGroup;
    private RectTransform exitButtonRectTransform;


    private float durationFadeButtons = 5;

    void Awake()
    {
        newGameButton = transform.GetChild(0).gameObject;
        loadButton = transform.GetChild(1).gameObject;
        settingsButton = transform.GetChild(2).gameObject;
        exitButton = transform.GetChild(3).gameObject;

        newGameButtonCanvasGroup = newGameButton.GetComponent<CanvasGroup>();
        newGameButtonRectTransform = newGameButton.GetComponent<RectTransform>();

        loadButtonCanvasGroup = loadButton.GetComponent<CanvasGroup>();
        loadButtonRectTransform = loadButton.GetComponent<RectTransform>();

        settingsButtonCanvasGroup = settingsButton.GetComponent<CanvasGroup>();
        settingsButtonRectTransform = settingsButton.GetComponent<RectTransform>();

        exitButtonCanvasGroup = exitButton.GetComponent<CanvasGroup>();
        exitButtonRectTransform = exitButton.GetComponent<RectTransform>();

        newGameScript = newGameGameobject.GetComponent<NewGameScript>();
        newGameScript.OnCloseModal += HandleOnCloseSubModal;
        newGameScript.Setup();


        loadGameScript = loadGameGameobject.GetComponent<LoadGameScript>();
        loadGameScript.OnCloseModal += HandleOnCloseSubModal;
        loadGameScript.Setup();



    }

    void Start()
    {


    }

    private void SetupAlertExitGame()
    {
        canvasGroupAlertModal = alertExitCanvasGameOject.GetComponent<CanvasGroup>();
        rectTransformAlertModal = alertExitCanvasGameOject.GetComponent<RectTransform>();
        alertExitCanvasGameOject.transform.Find("Background/OkButtonExit").GetComponent<Button>().onClick.AddListener(() =>
        {
            Application.Quit();

        });
        alertExitCanvasGameOject.transform.Find("Background/CancelButtonExit").GetComponent<Button>().onClick.AddListener(() =>
        {
            HandleOnCloseSubModal();
            OnCloseAlertExitModal();
        });
    }


    private void ShowAlertExitModal()
    {
        canvasGroupAlertModal.alpha = 0;
        rectTransformAlertModal.localScale = Vector3.zero;
        alertExitCanvasGameOject.SetActive(true);
        canvasGroupAlertModal.DOFade(1, 1).SetEase(Ease.OutQuint);
        rectTransformAlertModal.DOScale(new Vector3(0.0147F, 0.0147F, 0.0147F), 1f).SetEase(Ease.OutQuint);
    }

    private void OnCloseAlertExitModal()
    {
        canvasGroupAlertModal.DOFade(0, 1).SetEase(Ease.OutQuint);
        rectTransformAlertModal.DOScale(Vector3.zero, 1).SetEase(Ease.OutQuint);
    }


    public void OnOKWelcomeModalPressed()
    {
        gameObject.SetActive(true);
        newGameButtonCanvasGroup.alpha = 0f;
        loadButtonCanvasGroup.alpha = 0f;
        settingsButtonCanvasGroup.alpha = 0f;
        exitButtonCanvasGroup.alpha = 0f;

        newGameButtonRectTransform.DOAnchorPos3D(new(-375, 45, 0), 1f).SetEase(Ease.OutQuad).SetDelay(0f);
        newGameButtonCanvasGroup.DOFade(1, durationFadeButtons).SetEase(Ease.OutQuint).SetDelay(0f);

        loadButtonRectTransform.DOAnchorPos3D(new(-375, 14.8f, 0), 1f).SetEase(Ease.OutQuad).SetDelay(0.2f);
        loadButtonCanvasGroup.DOFade(1, durationFadeButtons).SetEase(Ease.OutQuint).SetDelay(0.2f);

        settingsButtonRectTransform.DOAnchorPos3D(new(-375, -13.1f, 0), 1f).SetEase(Ease.OutQuad).SetDelay(0.4f);
        settingsButtonCanvasGroup.DOFade(1, durationFadeButtons).SetEase(Ease.OutQuint).SetDelay(0.4f);

        exitButtonRectTransform.DOAnchorPos3D(new(-375, -16f, 0), 1f).SetEase(Ease.OutQuad).SetDelay(0.6f);
        exitButtonCanvasGroup.DOFade(1, durationFadeButtons).SetEase(Ease.OutQuint).SetDelay(0.6f);

    }

    public void OnButtonClicked(int index)
    {
        switch (index)
        {
            case 0:
                FadeOutAllButtons();
                newGameScript.CheckGameData();
                newGameScript.OnShowNewGameModal();
                break;
            case 1:
                FadeOutAllButtons();
                loadGameScript.CheckGameData();
                loadGameScript.OnShowLoadGameModal();

                break;
            case 2:
                FadeOutAllButtons();
                break;
            case 3:
                FadeOutAllButtons();
                ShowAlertExitModal();
                break;
            default:
                break;

        }
    }


    private void FadeOutAllButtons()
    {
        newGameButtonCanvasGroup.DOFade(0, .3f).SetEase(Ease.OutQuint);
        loadButtonCanvasGroup.DOFade(0, .3f).SetEase(Ease.OutQuint);
        settingsButtonCanvasGroup.DOFade(0, .3f).SetEase(Ease.OutQuint);
        exitButtonCanvasGroup.DOFade(0, .3f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            gameObject.SetActive(false);
        });

    }

    private void FadeInAllButtons()
    {
        gameObject.SetActive(true);
        newGameButtonCanvasGroup.DOFade(1, .3f).SetEase(Ease.OutQuint);
        loadButtonCanvasGroup.DOFade(1, .3f).SetEase(Ease.OutQuint);
        settingsButtonCanvasGroup.DOFade(1, .3f).SetEase(Ease.OutQuint);
        exitButtonCanvasGroup.DOFade(1, .3f).SetEase(Ease.OutQuint);
    }


    private void HandleOnCloseSubModal()
    {
        FadeInAllButtons();
    }


}
