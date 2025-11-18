using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StageModal : MonoBehaviour
{
    // Start is called before the first frame update
    private readonly List<Button> listStage = new List<Button>();
    void Awake()
    {
        GetLevelSelectionButtonComponent();
        LoadGameData();
    }

    void Start()
    {

    }

    public void BackToMenu()
    {
        GameManager.Instance.SwitchSceneToPosition("MenuScene", "SpawnPoint");

    }

    private void GetLevelSelectionButtonComponent()
    {
        listStage.Clear();
        for (int i = 1; i < 14; i++)
        {

            listStage.Add(gameObject.transform.GetChild(0).GetChild(i).GetComponent<Button>());
        }
    }

    private void LoadGameData()
    {
        // GameManager.Instance.LoadUserGameData(index);
        float userLevel = GameManager.Instance.currentUserGameData.level;
        for (int i = 0; i < listStage.Count; i++)
        {
            int currentIndex = i;
            if (i < userLevel)
            {

                listStage[i].interactable = true;
                listStage[i].onClick.AddListener(() => { SetLevelSelectionDataBasedOnUserData(currentIndex); });
            }
            else
            {
                listStage[i].interactable = false;
            }


        }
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
