using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;

public class ObjectController : MonoBehaviour
{
    [Header("VR Controller")]
    public Transform controllerTransform; // Your VR controller transform
    public LayerMask raycastLayers = -1;  // What layers to hit with raycast



    [Header("Placement Settings")]
    public float raycastDistance = 100f;

    // State management
    private enum PlacementState { Browsing, Placing }
    private PlacementState currentState = PlacementState.Browsing;

    private GameObject currentObject;
    bool wasGripPressed;
    private PlaceableObject currentPlaceableScript;

    private GameObject selectedPlacedObject;
    public string rendererChildName;

    public Vector3 degree;

    public SaveLoadData saveLoadData;
    public static ObjectController Instance { get; private set; }

    public Action<bool> onSelectPlacedItem;
    bool isSelectPlacedItem = false;

    protected virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this as ObjectController;
        }
    }


    [SerializeField] GameObject interactionPopup;



    void Update()
    {
        if (currentState == PlacementState.Browsing)
        {
            CheckForPlacedObject();
            // Check for selecting placed objects

        }
        else

        if (currentState == PlacementState.Placing && currentObject != null)
        {
            UpdateObjectPosition();
            // HandleInput();
            // RotateObject();

        }
    }





    public void RotateObject()
    {
        if (currentState == PlacementState.Placing && currentObject != null)
        {
            currentPlaceableScript.RotateObject(degree); // Your grip button handler

        }


    }

    public void SelectObject(GameObject prefab)
    {
        if (currentState == PlacementState.Browsing)
        {
            // Instantiate the object
            currentObject = Instantiate(prefab);
            Scene targetScene = SceneManager.GetSceneByName("HomeBaseScene");
            if (targetScene.isLoaded)
            {
                // Move object into that scene
                SceneManager.MoveGameObjectToScene(currentObject, targetScene);
            }
            else
            {
                Debug.LogError("Scene " + "HomeBaseScene" + " is not loaded!");
            }

            // Add PlaceableObject script if it doesn't exist
            currentPlaceableScript = currentObject.GetComponent<PlaceableObject>();
            if (currentPlaceableScript == null)
            {
                currentPlaceableScript = currentObject.AddComponent<PlaceableObject>();
            }

            currentPlaceableScript.rendererChildName = rendererChildName;



            // Change state to placing
            currentState = PlacementState.Placing;


        }
    }


    void UpdateObjectPosition()
    {
        // Option 1: Simple 3-meter offset (no raycast)
        Vector3 targetPosition = controllerTransform.position + (controllerTransform.forward * 7f);
        currentObject.transform.position = targetPosition;
    }


    public void HandleInput()
    {
        if (currentState == PlacementState.Placing && currentObject != null)
        {
            if (currentPlaceableScript.CanBePlaced())
            {

                ConfirmPlacement();

            }
        }
        // Check for controller trigger press (you may need to adapt this to your VR input system)
        // For now, using mouse click as example - replace with your VR input

    }

    void ConfirmPlacement()
    {
        if (currentObject != null)
        {
            // Restore original material and finalize placement
            currentPlaceableScript.RestoreOriginalMaterial();
            currentPlaceableScript.SetPlaced(true);
            // Object is now permanently placed
            currentObject = null;
            currentPlaceableScript = null;

            // Return to browsing state
            currentState = PlacementState.Browsing;
            saveLoadData.SaveRoomData();

        }
    }


    void CheckForPlacedObject()
    {
        Ray ray = new Ray(controllerTransform.position, controllerTransform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, raycastDistance))
        {
            PlaceableObject placeable = hit.collider.GetComponent<PlaceableObject>();
            if (placeable != null && placeable.IsPlaced())
            {
                onSelectPlacedItem = (result) =>
                {
                    isSelectPlacedItem = result;
                    if (isSelectPlacedItem)
                    {
                        selectedPlacedObject = hit.collider.gameObject;
                        ShowInteractionPopupAt(hit.point);
                    }
                    isSelectPlacedItem = false;
                };


                // if (Input.GetMouseButtonDown(1)) // Replace with your VR input
                // {

                // }
            }


        }
    }

    // REPLACE ShowInteractionPopup() WITH THIS:
    void ShowInteractionPopupAt(Vector3 worldPosition)
    {
        Debug.Log("Select Object");
        if (interactionPopup != null)
        {
            // Position popup at clicked location
            interactionPopup.transform.position = worldPosition;

            // Make popup face the player
            interactionPopup.transform.LookAt(controllerTransform.position);

            // Rotate 180 degrees to show the front face
            interactionPopup.transform.Rotate(0, 180, 0);

            // Optional: Move popup slightly towards player so it's visible
            Vector3 direction = (controllerTransform.position - worldPosition).normalized;
            Vector3 offsetToPlayer = direction * 0.5f; // 0.5m towards player
            interactionPopup.transform.position = worldPosition + offsetToPlayer;

            interactionPopup.GetComponent<ConfigurationItem>().ShowModalKonfiguration();
        }
    }

    public void DeleteSelectedObject()
    {
        if (selectedPlacedObject != null)
        {
            GameManager.Instance.AddScore(GetObjectValueAdvanced(selectedPlacedObject.name));
            Debug.Log("Destroy the game object");
            Destroy(selectedPlacedObject);
            selectedPlacedObject = null;

            // Hide popup
            interactionPopup.GetComponent<ConfigurationItem>().HideModalKonfiguration();
            StartCoroutine(SaveAfterDestroy());


        }

    }

    IEnumerator SaveAfterDestroy()
    {
        yield return null; // Wait one frame
        saveLoadData.SaveRoomData();
    }

    public void EditSelectedObject()
    {
        if (selectedPlacedObject != null)
        {
            // Make this object follow raycast again
            currentObject = selectedPlacedObject;
            currentPlaceableScript = currentObject.GetComponent<PlaceableObject>();

            // Mark as not placed anymore
            currentPlaceableScript.SetPlaced(false);

            // Change to placing state
            currentState = PlacementState.Placing;

            // Hide popup
            interactionPopup.GetComponent<ConfigurationItem>().HideModalKonfiguration();
            selectedPlacedObject = null;
        }
    }

    public int GetObjectValueAdvanced(string objectName)
    {
        string name = objectName.ToLower().Replace("(clone)", ""); // Clean name

        // Check for specific keywords
        if (name.Contains("pot"))
            return 20;
        if (name.Contains("rumah"))
            return 1000;
        if (name.Contains("pohon"))
            return 100;      // Example: add more mappings
        if (name.Contains("sakura"))
            return 100;
        // Example: add more mappings
        if (name.Contains("stone"))
            return 50;
        if (name.Contains("pavilion"))
            return 400;

        return 10; // Default
    }

}
