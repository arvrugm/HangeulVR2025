
using UnityEngine;

public class SpawnActivatorScript : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject[] objectsToActivate;
    void Start()
    {
        UnlockAnchors();
    }


    public void UnlockAnchors()
    {
        int currentUserGameLevel = GameManager.Instance.currentUserGameData.level;
        switch (currentUserGameLevel)
        {
            case >= 13:
                objectsToActivate[0].SetActive(true);
                objectsToActivate[1].SetActive(true);
                objectsToActivate[2].SetActive(true);
                objectsToActivate[3].SetActive(true);
                objectsToActivate[4].SetActive(true);
                objectsToActivate[5].SetActive(true);
                objectsToActivate[6].SetActive(true);
                break;
            case >= 12:
                objectsToActivate[0].SetActive(true);
                objectsToActivate[1].SetActive(true);
                objectsToActivate[2].SetActive(true);
                objectsToActivate[3].SetActive(true);
                objectsToActivate[4].SetActive(true);
                objectsToActivate[5].SetActive(true);
                break;
            case >= 10:
                objectsToActivate[0].SetActive(true);
                objectsToActivate[1].SetActive(true);
                objectsToActivate[2].SetActive(true);
                objectsToActivate[3].SetActive(true);
                objectsToActivate[4].SetActive(true);
                break;
            case >= 8:
                objectsToActivate[0].SetActive(true);
                objectsToActivate[1].SetActive(true);
                objectsToActivate[2].SetActive(true);
                objectsToActivate[3].SetActive(true);
                break;
            case >= 6:
                objectsToActivate[0].SetActive(true);
                objectsToActivate[1].SetActive(true);
                objectsToActivate[2].SetActive(true);
                break;
            case >= 4:
                objectsToActivate[0].SetActive(true);
                objectsToActivate[1].SetActive(true);
                break;
            case >= 2:
                objectsToActivate[0].SetActive(true);
                break;





        }
    }
}
