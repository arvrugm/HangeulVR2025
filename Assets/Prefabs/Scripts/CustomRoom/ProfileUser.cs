using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ProfileUser : MonoBehaviour
{
    private SaveLoadData saveLoadData;
    // Start is called before the first frame update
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

    void Awake()
    {
        saveLoadData = FindObjectOfType<SaveLoadData>();
    }
    void Start()
    {


        saveLoadData.LoadRoomData();
        UserGameData userGameData = GameManager.Instance.currentUserGameData;
        transform.Find($"Data/SavedGameDataText/Name").GetComponent<TextMeshProUGUI>().text = userGameData.playerName;
        transform.Find($"Data/SavedGameDataText/Date").GetComponent<TextMeshProUGUI>().text = "Update: " + userGameData.completionDate;
        transform.Find($"Data/SavedGameDataText/Stage").GetComponent<TextMeshProUGUI>().text = "Stage " + GetMappedValue(userGameData.level);
        transform.Find($"Data/SavedGameDataText/Point/Number").GetComponent<TextMeshProUGUI>().text = userGameData.score.ToString();
        GameManager.Instance.OnCoinEarned = (coins) =>
      {
          transform.Find($"Data/SavedGameDataText/Point/Number").GetComponent<TextMeshProUGUI>().text = coins.ToString();
      };
    }

    // Update is called once per frame
    void Update()
    {

    }
}
