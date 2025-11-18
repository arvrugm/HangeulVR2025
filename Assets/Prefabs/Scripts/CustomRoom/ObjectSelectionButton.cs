using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObjectSelectionButton : MonoBehaviour
{
    [Header("Object Settings")]
    public GameObject prefabToSpawn;
    private ObjectController objectPlacer;

    public CautionItem cautionItem;

    public int prize;

    private Button button;
    public Vector3 degree;

    public string rendererChildName;

    void Start()
    {

        button = GetComponent<Button>();
        button.onClick.AddListener(OnButtonClick);

        // Find the VRObjectPlacer in scene if not assigned
        if (objectPlacer == null)
        {
            objectPlacer = FindObjectOfType<ObjectController>();
        }

    }

    void OnButtonClick()
    {
        Debug.Log("======== ON BUTTON CLICKED ======");
        float userCoins = GameManager.Instance.currentUserGameData.score;
        if (userCoins >= prize)
        {
            cautionItem.HideInfoModal();
            if (objectPlacer != null && prefabToSpawn != null)
            {
                objectPlacer.degree = degree;
                objectPlacer.rendererChildName = rendererChildName;
                objectPlacer.SelectObject(prefabToSpawn);
            }
            Debug.Log("@@@@@@@@ REDUCE 0: " + prize);

            GameManager.Instance.ReduceScore(prize);


        }
        else
        {
            cautionItem.ShowCautionMoneyNotEnough();

        }

    }
}
