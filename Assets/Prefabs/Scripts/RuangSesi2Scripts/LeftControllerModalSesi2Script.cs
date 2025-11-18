using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class LeftControllerModalSesi2Script : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private CanvasGroup modalCanvasGroup;
    [SerializeField] private GameObject menuCanvasGameObject;
    [SerializeField] private TextMeshProUGUI coinEarned;
    [SerializeField] private TextMeshProUGUI levelText;

    private RectTransform modalRectTransform;
    private bool isShowModal = false;
    public static LeftControllerModalSesi2Script Instance;

    public Action<string> DebugAction;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        modalRectTransform = modalCanvasGroup.GetComponent<RectTransform>();

    }
    void Start()
    {
        coinEarned.text = GameManager.Instance.currentUserGameData.score.ToString();
        GameManager.Instance.OnCoinEarned = (coins) =>
        {
            coinEarned.text = coins.ToString();
        };
    }


    public void SetupCoinUser()
    {
        Debug.Log("!!!!!!!!! SETUP COIN !!!!!!!!!!");
        coinEarned.text = GameManager.Instance.currentUserGameData.score.ToString();
        GameManager.Instance.OnCoinEarned = (coins) =>
        {
            Debug.Log("Add Score 222");
            coinEarned.text = coins.ToString();
        };
    }

    public void OnClickButtonController()
    {
        string currentSceneName = GameManager.Instance.currentSceneName;
        Debug.Log("CURRENT SCENE NAMA IS " + currentSceneName);

        if (currentSceneName == "MenuScene" || currentSceneName == "HomeBaseScene")
        {
            return;
        }

        levelText.text = currentSceneName;

        if (!isShowModal)
        {
            // modalCanvasGroup.gameObject.SetActive(true);
            menuCanvasGameObject.SetActive(true);
            modalCanvasGroup.DOFade(1, 1).SetEase(Ease.OutQuad);
            modalRectTransform.DOScale(new Vector3(1, 1, 1), 1).SetEase(Ease.OutQuint).OnComplete(() =>
            {
                isShowModal = true;

            });
        }
        else
        {

            modalCanvasGroup.DOFade(0, 1).SetEase(Ease.OutQuad);
            modalRectTransform.DOScale(new Vector3(0, 0, 0), 1).SetEase(Ease.OutQuint).OnComplete(() =>
            {
                isShowModal = false;
                menuCanvasGameObject.SetActive(false);

                // modalCanvasGroup.gameObject.SetActive(false);


            });
        }
    }

    public void OnMoveToMenuScene()
    {
        modalCanvasGroup.DOFade(0, 1).SetEase(Ease.OutQuad);
        modalRectTransform.DOScale(new Vector3(0, 0, 0), 1).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            isShowModal = false;
            menuCanvasGameObject.SetActive(false);

            // modalCanvasGroup.gameObject.SetActive(false);


        });
        GameManager.Instance.SwitchSceneToPosition("HomeBaseScene", "SpawnPoint");

    }



}
