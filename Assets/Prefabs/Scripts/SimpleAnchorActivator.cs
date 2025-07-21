
using UnityEngine;

public class SimpleAnchorActivator : MonoBehaviour
{
    [Header("Objects to Control")]
    public GameObject[] objectsToActivate;
    public GameObject[] objectsToDeactivate;

    void Start()
    {
        // Debug setup
        Debug.Log($"Anchor '{gameObject.name}' is ready!");
        Debug.Log($"Objects to activate: {objectsToActivate.Length}");
        Debug.Log($"Objects to deactivate: {objectsToDeactivate.Length}");

        // Check collider setup
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogError($"No collider on {gameObject.name}!");
        }
        else if (!col.isTrigger)
        {
            Debug.LogError($"Collider on {gameObject.name} is not a trigger!");
        }
        else
        {
            Debug.Log($"Collider setup correct on {gameObject.name}");
        }
    }

    void Update()
    {
        // Visual debug - this should spam the console
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Space pressed - script is definitely running!");
        }
    }
    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Something entered anchor: {other.name} with tag: {other.tag}");

        // Check if player entered
        if (other.CompareTag("Player"))
        {
            Debug.Log("PLAYER DETECTED! Activating objects...");

            // Turn ON objects
            foreach (GameObject obj in objectsToActivate)
            {
                if (obj != null)
                {
                    obj.SetActive(true);
                    Debug.Log($"Activated: {obj.name}");
                }
            }

            // Turn OFF objects  
            foreach (GameObject obj in objectsToDeactivate)
            {
                if (obj != null)
                {
                    obj.SetActive(false);
                    Debug.Log($"Deactivated: {obj.name}");
                }
            }
        }
        else
        {
            Debug.Log($"Not player - tag is: '{other.tag}' (expected 'Player')");
        }
    }



    void OnTriggerExit(Collider other)
    {
        Debug.Log($"Something left anchor: {other.name}");
    }
}