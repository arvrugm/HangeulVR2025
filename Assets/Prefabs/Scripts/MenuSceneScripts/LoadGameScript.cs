using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadGameScript : MonoBehaviour
{
    // Start is called before the first frame update
    private CanvasGroup canvasGroupLoadGameModal;
    private RectTransform rectTransformLoadGameModal;

    [SerializeField] private GameObject levelSelectionLoadGameModal;
    private CanvasGroup canvasGroupLevelSelection;
    private RectTransform rectTransformLevelSelection;

    public event Action OnCloseModal;

    private List<UserGameData> listUserGameData;

    private readonly List<Button> listStage = new List<Button>();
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

        canvasGroupLoadGameModal = gameObject.GetComponent<CanvasGroup>();
        rectTransformLoadGameModal = gameObject.GetComponent<RectTransform>();
        canvasGroupLevelSelection = levelSelectionLoadGameModal.GetComponent<CanvasGroup>();
        rectTransformLevelSelection = levelSelectionLoadGameModal.GetComponent<RectTransform>();
        listUserGameData = GameManager.Instance.listUserGameData;
        CheckUserGameData();
        GetLevelSelectionButtonComponent();


    }

    public void OnShowLoadGameModal()
    {
        canvasGroupLoadGameModal.alpha = 0;
        rectTransformLoadGameModal.localScale = Vector3.zero;
        gameObject.SetActive(true);
        canvasGroupLoadGameModal.DOFade(1, 1f).SetEase(Ease.OutQuint);
        rectTransformLoadGameModal.DOScale(new Vector3(0.0147F, 0.0147F, 0.0147F), 1f).SetEase(Ease.OutQuint);
    }


    public void OnCloseLoadGameModal(bool isInvokeMenuButtons = true)
    {
        canvasGroupLoadGameModal.DOFade(0, 1f).SetEase(Ease.OutQuint);
        rectTransformLoadGameModal.DOScale(Vector3.zero, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
        if (isInvokeMenuButtons) OnCloseModal.Invoke();
    }

    private void GetLevelSelectionButtonComponent()
    {
        listStage.Clear();
        for (int i = 1; i < 14; i++)
        {

            listStage.Add(levelSelectionLoadGameModal.transform.GetChild(0).GetChild(i).GetComponent<Button>());
        }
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

                transform.Find($"Background/Slot{i + 1}/EmptyGameDataText").gameObject.SetActive(true);
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText").gameObject.SetActive(false);
            }


            transform.Find($"Background/Slot{i + 1}").GetComponent<Button>().onClick.AddListener(() =>
                {
                    if (userGameData.hasData)
                    {
                        GameManager.Instance.currentSelectedSlotGame = optionIndex;
                        StartCoroutine(LoadDataWithDelay(optionIndex));
                    }
                    else
                    {

                        // Enter name user
                        Debug.LogError("Cannot Load Game");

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



    IEnumerator LoadDataWithDelay(int optionIndex)
    {
        LoadGameData(optionIndex);

        yield return new WaitForSeconds(0.00000000001f);
        GameManager.Instance.SwitchSceneToPosition("HomeBaseScene", "SpawnPoint");
        // OnShowSelectionLoadGameModal();
    }


    private void LoadGameData(int index)
    {
        GameManager.Instance.LoadUserGameData(index);
        // float userLevel = GameManager.Instance.currentUserGameData.level;
        // for (int i = 0; i < listStage.Count; i++)
        // {
        //     int currentIndex = i;
        //     if (i < userLevel)
        //     {

        //         listStage[i].interactable = true;
        //         listStage[i].onClick.AddListener(() => { SetLevelSelectionDataBasedOnUserData(currentIndex); });
        //     }
        //     else
        //     {
        //         listStage[i].interactable = false;
        //     }


        // }
    }

    private void OnShowSelectionLoadGameModal()
    {
        canvasGroupLevelSelection.alpha = 0;
        rectTransformLevelSelection.localScale = Vector3.zero;
        levelSelectionLoadGameModal.SetActive(true);
        gameObject.SetActive(false);
        canvasGroupLevelSelection.DOFade(1, 1f).SetEase(Ease.OutQuint);
        rectTransformLevelSelection.DOScale(new Vector3(0.0147F, 0.0147F, 0.0147F), 1f).SetEase(Ease.OutQuint);
    }


    public void OnCloseSelectionLoadGameModal()
    {

        canvasGroupLevelSelection.DOFade(0, 1f).SetEase(Ease.OutQuint);
        rectTransformLevelSelection.DOScale(Vector3.zero, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            levelSelectionLoadGameModal.SetActive(false);
        });
        OnShowLoadGameModal();


    }

    private void SetLevelSelectionDataBasedOnUserData(int index)
    {
        LeftControllerModalSesi2Script.Instance.SetupCoinUser();

        switch (index)
        {
            case 0:
                GameManager.Instance.SwitchSceneToPosition("HistoryHangulExplanationScene", "SpawnPoint");
                break;
            case 1:
                GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz", delayToFadeOut: 3);
                break;
            case 2:
                GameManager.Instance.SwitchSceneToPosition("RuangSesi2", "SpawnPoint");
                break;
            case 3:
                GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz1", delayToFadeOut: 3);
                break;
            case 4:
                GameManager.Instance.SwitchSceneToPosition("RuangSesi3", "SpawnPoint");
                break;
            case 5:
                GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz2", delayToFadeOut: 3);
                break;
            case 6:
                GameManager.Instance.SwitchSceneToPosition("RuangSesi4", "SpawnPoint");
                break;
            case 7:
                GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz3", delayToFadeOut: 3);
                break;
            case 8:
                GameManager.Instance.SwitchSceneToPosition("RuangSesi5", "SpawnPoint");
                break;
            case 9:
                GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz4", delayToFadeOut: 3);
                break;
            case 10:
                GameManager.Instance.SwitchSceneToPosition("RuangSesi6", "SpawnPoint");
                break;
            case 11:
                GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz5", delayToFadeOut: 3);
                break;
            case 12:
                GameManager.Instance.SwitchSceneToPosition("QuizScene", "SpawnPointQuiz6", delayToFadeOut: 3);
                break;
            default:
                return;
        }
    }
}
