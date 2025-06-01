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

    public event Action OnCloseModal;

    private List<UserGameData> listUserGameData;

    public void Setup()
    {

        canvasGroupLoadGameModal = gameObject.GetComponent<CanvasGroup>();
        rectTransformLoadGameModal = gameObject.GetComponent<RectTransform>();
        listUserGameData = GameManager.Instance.listUserGameData;
        CheckUserGameData();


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

                transform.Find($"Background/Slot{i + 1}/EmptyGameDataText").gameObject.SetActive(true);
                transform.Find($"Background/Slot{i + 1}/SavedGameDataText").gameObject.SetActive(false);
            }


            transform.Find($"Background/Slot{i + 1}").GetComponent<Button>().onClick.AddListener(() =>
                {
                    if (userGameData.hasData)
                    {
                        GameManager.Instance.currentSelectedSlotGame = optionIndex;
                        LoadGameNow();
                    }
                    else
                    {

                        // Enter name user
                        Debug.LogError("Cannot Load Game");

                    }
                });
        }
    }


    private void LoadGameNow()
    {
        Debug.Log("Load Game Now");
    }
}
