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

    private bool isAcceptedToCloseInputNameModal = true;
    private bool isAcceptedToOpenInputNameModal = true;

    private bool isAcceptedToShowAlertModal = true;
    private static readonly Dictionary<int, int> indexMap = new Dictionary<int, int>
{
    { 13, 6 },
    { 12, 6 },
    { 11, 6 },
    { 10, 5 },
    { 9, 5 },
    { 8, 4 },
    { 7, 4 },
    { 6, 3 },
    { 5, 3 }, // updated
    { 4, 2 },
    { 3, 2 },
    { 2, 1 },
    { 1, 1 }
};

    public static int GetMappedValue(int input)
    {
        return indexMap.TryGetValue(input, out var value) ? value : -1;
    }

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
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText/Stage").GetComponent<TextMeshProUGUI>().text = "Stage " + GetMappedValue(userGameData.level);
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
                        if (!isAcceptedToShowAlertModal)
                        {
                            return;
                        }
                        GameManager.Instance.currentSelectedSlotGame = optionIndex;
                        OnCloseNewGameModal(false);
                        OnShowAlertReplaceCurrentData();
                    }
                    else
                    {
                        if (!isAcceptedToOpenInputNameModal)
                        {
                            return;
                        }
                        GameManager.Instance.currentSelectedSlotGame = optionIndex;
                        OnCloseNewGameModal(false);
                        OnShowInputNameModal();
                        // Enter name user
                    }
                });
        }
    }

    public void CheckGameData()
    {
        GameManager.Instance.ReinizializeData();
        List<UserGameData> listUser = GameManager.Instance.listUserGameData;
        for (int i = 0; i < listUser.Count; i++)
        {




            UserGameData userGameData = listUser[i];

            if (userGameData.hasData)
            {


                //Set Data to UI
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText/Name").GetComponent<TextMeshProUGUI>().text = userGameData.playerName;
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText/Date").GetComponent<TextMeshProUGUI>().text = userGameData.completionDate;
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText/Stage").GetComponent<TextMeshProUGUI>().text = "Stage " + GetMappedValue(userGameData.level);
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText/Point/Number").GetComponent<TextMeshProUGUI>().text = userGameData.score.ToString();



            }

        }
    }


    private void OnShowInputNameModal()
    {
        isAcceptedToCloseInputNameModal = false;
        canvasGroupInputName.alpha = 0;
        rectTransformInputName.localScale = Vector3.zero;
        inputNameCanvasGameOject.SetActive(true);
        canvasGroupInputName.DOFade(1, 1).SetEase(Ease.OutQuint);
        rectTransformInputName.DOScale(new Vector3(0.0147F, 0.0147F, 0.0147F), 1f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            isAcceptedToCloseInputNameModal = true;

        });
    }


    public void OnCloseInputNameModal()
    {
        if (!isAcceptedToCloseInputNameModal)
        {
            return;
        }
        isAcceptedToOpenInputNameModal = false;
        canvasGroupInputName.DOFade(0, 1).SetEase(Ease.OutQuint);
        rectTransformInputName.DOScale(Vector3.zero, 1).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            isAcceptedToOpenInputNameModal = true;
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
        isAcceptedToShowAlertModal = false;
        canvasGroupAlertModal.DOFade(0, 1).SetEase(Ease.OutQuint);
        rectTransformAlertModal.DOScale(Vector3.zero, 1).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            isAcceptedToShowAlertModal = true;

            alertCanvasGameOject.SetActive(false);
        });
        if (isInvokeNewGameModal) OnShowNewGameModal();
    }

    private void CreateNewDataGame(string name)
    {

        GameManager.Instance.SaveUserGameData(name, 1, 0);
        GameManager.Instance.SwitchSceneToPosition("HomeBaseScene", "SpawnPoint");
        LeftControllerModalSesi2Script.Instance.SetupCoinUser();
    }

}
