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
    private CanvasGroup canvasGroupNewGameModal;
    private RectTransform rectTransformNewGameModal;


    public event Action OnCloseModal;

    private List<UserGameData> listUserGameData;

    public void Setup()
    {
        canvasGroupNewGameModal = gameObject.GetComponent<CanvasGroup>();
        GameObject backgroundGameObject = transform.GetChild(0).gameObject;
        rectTransformNewGameModal = backgroundGameObject.GetComponent<RectTransform>();
        listUserGameData = GameManager.Instance.listUserGameData;
        CheckUserGameData();
    }


    public void OnShowNewGameModal()
    {
        canvasGroupNewGameModal.alpha = 0;
        rectTransformNewGameModal.localScale = Vector3.zero;
        gameObject.SetActive(true);
        canvasGroupNewGameModal.DOFade(1, 1f).SetEase(Ease.OutQuint);
        rectTransformNewGameModal.DOScale(new Vector3(0.49619f, 0.49619f, 0.49619f), 1f).SetEase(Ease.OutQuint);
    }
    public void OnCloseNewGameModal()
    {
        canvasGroupNewGameModal.DOFade(0, 1f).SetEase(Ease.OutQuint);
        rectTransformNewGameModal.DOScale(Vector3.zero, 1f).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
        OnCloseModal.Invoke();
    }

    private void CheckUserGameData()
    {
        for (int i = 0; i < listUserGameData.Count; i++)
        {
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
                        // Modal Caution ro replace current Data
                    }
                    else
                    {
                        // Enter name user
                    }
                });
        }
    }
}
