using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewGameScript : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] private GameObject inputNameCanvasGameOject;
    private CanvasGroup canvasGroupInputName;
    private RectTransform rectTransformInputName;


    [SerializeField] private GameObject alertCanvasGameOject;
    private CanvasGroup canvasGroupAlertModal;
    private RectTransform rectTransformAlertModal;



    private CanvasGroup canvasGroupNewGameModal;
    private RectTransform rectTransformNewGameModal;

    private InputKeyboardScript inputKeyboardScript;
    public event Action OnCloseModal;

    private List<UserGameData> listUserGameData;

    public void Setup()
    {
        inputKeyboardScript = inputNameCanvasGameOject.GetComponentInChildren<InputKeyboardScript>();
        canvasGroupNewGameModal = gameObject.GetComponent<CanvasGroup>();
        GameObject backgroundGameObject = transform.GetChild(0).gameObject;
        rectTransformNewGameModal = backgroundGameObject.GetComponent<RectTransform>();
        listUserGameData = GameManager.Instance.listUserGameData;
        CheckUserGameData();
        SetupInputNameModal();
        SetupAlertModal();
    }


    private void SetupInputNameModal()
    {
        canvasGroupInputName = inputNameCanvasGameOject.GetComponent<CanvasGroup>();
        rectTransformInputName = inputNameCanvasGameOject.GetComponent<RectTransform>();
        inputKeyboardScript.OnOkeSetName += CreateNewDataGame;
    }

    private void SetupAlertModal()
    {
        canvasGroupAlertModal = alertCanvasGameOject.GetComponent<CanvasGroup>();
        rectTransformAlertModal = alertCanvasGameOject.GetComponent<RectTransform>();
        alertCanvasGameOject.transform.Find("Background/OkButton").GetComponent<Button>().onClick.AddListener(() =>
        {
            OnShowInputNameModal();
            OnCloseAlertReplaceCurrentData(false);

        });
        alertCanvasGameOject.transform.Find("Background/CancelButton").GetComponent<Button>().onClick.AddListener(() =>
        {
            OnCloseAlertReplaceCurrentData();
        });

    }


    public void OnShowNewGameModal()
    {
        canvasGroupNewGameModal.alpha = 0;
        rectTransformNewGameModal.localScale = Vector3.zero;
        gameObject.SetActive(true);
        canvasGroupNewGameModal.DOFade(1, 1f).SetEase(Ease.OutQuint);
        rectTransformNewGameModal.DOScale(new Vector3(0.49619f, 0.49619f, 0.49619f), 1f).SetEase(Ease.OutQuint);
    }
    public void OnCloseNewGameModal(bool isInvokeMenuButtons = true)
    {
        canvasGroupNewGameModal.DOFade(0, 1f).SetEase(Ease.OutQuint);
        rectTransformNewGameModal.DOScale(Vector3.zero, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
        if (isInvokeMenuButtons) OnCloseModal.Invoke();
    }

    private void CheckUserGameData()
    {
        for (int i = 0; i < listUserGameData.Count; i++)
        {

            int optionIndex = i;
            UserGameData userGameData = listUserGameData[i];
            if (userGameData.hasData)
            {

                Debug.Log($"USER{i + 1} Has Data");
                transform.Find($"Background/Slot{i + 1}/EmptyGameDataText").gameObject.SetActive(false);
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText").gameObject.SetActive(true);

                //Set Data to UI
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText/Name").GetComponent<TextMeshProUGUI>().text = userGameData.playerName;
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText/Date").GetComponent<TextMeshProUGUI>().text = userGameData.completionDate;
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText/Stage").GetComponent<TextMeshProUGUI>().text = "Stage " + userGameData.level;
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText/Point/Number").GetComponent<TextMeshProUGUI>().text = userGameData.score.ToString();



            }
            else
            {
                Debug.Log($"USER{i + 1} NOOOOOO DATA");

                transform.Find($"Background/Slot{i + 1}/EmptyGameDataText").gameObject.SetActive(true);
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText").gameObject.SetActive(false);
            }


            transform.Find($"Background/Slot{i + 1}").GetComponent<Button>().onClick.AddListener(() =>
                {
                    if (userGameData.hasData)
                    {
                        GameManager.Instance.currentSelectedSlotGame = optionIndex;
                        OnCloseNewGameModal(false);
                        OnShowAlertReplaceCurrentData();
                    }
                    else
                    {
                        GameManager.Instance.currentSelectedSlotGame = optionIndex;
                        OnCloseNewGameModal(false);
                        OnShowInputNameModal();
                        // Enter name user
                    }
                });
        }
    }


    private void OnShowInputNameModal()
    {
        canvasGroupInputName.alpha = 0;
        rectTransformInputName.localScale = Vector3.zero;
        inputNameCanvasGameOject.SetActive(true);
        canvasGroupInputName.DOFade(1, 1).SetEase(Ease.OutQuint);
        rectTransformInputName.DOScale(new Vector3(0.0147F, 0.0147F, 0.0147F), 1f).SetEase(Ease.OutQuint);
    }


    public void OnCloseInputNameModal()
    {
        canvasGroupInputName.DOFade(0, 1).SetEase(Ease.OutQuint);
        rectTransformInputName.DOScale(Vector3.zero, 1).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            inputNameCanvasGameOject.SetActive(false);
        });
        OnShowNewGameModal();

    }

    private void OnShowAlertReplaceCurrentData()
    {
        canvasGroupAlertModal.alpha = 0;
        rectTransformAlertModal.localScale = Vector3.zero;
        alertCanvasGameOject.SetActive(true);
        canvasGroupAlertModal.DOFade(1, 1).SetEase(Ease.OutQuint);
        rectTransformAlertModal.DOScale(new Vector3(0.0147F, 0.0147F, 0.0147F), 1f).SetEase(Ease.OutQuint);

    }

    private void OnCloseAlertReplaceCurrentData(bool isInvokeNewGameModal = true)
    {
        canvasGroupAlertModal.DOFade(0, 1).SetEase(Ease.OutQuint);
        rectTransformAlertModal.DOScale(Vector3.zero, 1).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            alertCanvasGameOject.SetActive(false);
        });
        if (isInvokeNewGameModal) OnShowNewGameModal();
    }

    private void CreateNewDataGame(string name)
    {
        GameManager.Instance.SaveUserGameData(name, 1, 0);
        GameManager.Instance.SwitchSceneToPosition("HistoryHangulExplanationScene", "SpawnPoint");
    }

}
