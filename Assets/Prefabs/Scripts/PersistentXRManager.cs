using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.SceneManagement;

public class PersistentXRManager : MonoBehaviour
{
    public static PersistentXRManager Instance { get; private set; }

    // Reference to your XR Origin GameObject
    [SerializeField] private GameObject xrOrigin;
    public static XRInteractionManager XRInteractionManagerInstance { get; private set; }

    private XRInteractionManager interactionManager;

    private GameManager gameManager;

    private void Awake()
    {
        if (XRInteractionManagerInstance != null && XRInteractionManagerInstance != this)
        {
            Destroy(gameObject);
            return;
        }

        XRInteractionManagerInstance = GetComponent<XRInteractionManager>();
        interactionManager = XRInteractionManagerInstance;

        // Make persistent across scenes
        DontDestroyOnLoad(gameObject);

        // Subscribe to scene loaded events
        SceneManager.sceneLoaded += OnSceneLoaded;
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;

            // Make both the XR Managers and XR Origin persist
            DontDestroyOnLoad(gameObject);

            // If XR Origin wasn't assigned in inspector, try to find it
            if (xrOrigin == null)
            {
                xrOrigin = GameObject.Find("XR Origin (XR Rig)");
            }

            // Make the XR Origin persist as well
            if (xrOrigin != null)
            {
                DontDestroyOnLoad(xrOrigin);
            }
            else
            {
                Debug.LogError("XR Origin not found! Make sure to assign it in the inspector.");
            }
        }
        else
        {
            // If an instance already exists, destroy the duplicate XR components
            Destroy(gameObject);

            // If there's an XR Origin attached to this manager, destroy it too
            // since we already have a persistent one
            if (xrOrigin != null)
            {
                Destroy(xrOrigin);
            }
        }
    }
    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void Start()
    {

        // Find the GameManager
        gameManager = GameManager.Instance;

        if (gameManager != null)
        {
            // Load the menu scene
            StartCoroutine(LoadMenuAfterDelay());
        }
        else
        {
            Debug.LogError("GameManager not found! Make sure it's in the scene and initialized before this script runs.");
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Auto-setup interactables in new scene
        SetupInteractablesInScene();
    }

    private void SetupInteractablesInScene()
    {
        // Find all interactables that need the manager
        var interactables = FindObjectsOfType<UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable>();

        foreach (var interactable in interactables)
        {
            if (interactable.interactionManager == null)
            {
                interactable.interactionManager = XRInteractionManagerInstance;
            }
        }

        // Find all interactors that need the manager
        var interactors = FindObjectsOfType<UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor>();

        foreach (var interactor in interactors)
        {
            if (interactor.interactionManager == null)
            {
                interactor.interactionManager = XRInteractionManagerInstance;
            }
        }
    }

    private IEnumerator LoadMenuAfterDelay()
    {
        // Small delay to ensure everything is initialized



        // Load the menu scene
        gameManager.SwitchSceneToPosition("MenuScene", "SpawnPoint", true);
        yield return new WaitForSeconds(0.1f);
    }

    // Method to reposition the XR Origin at a spawn point
    public void RepositionXROrigin(Transform spawnPoint)
    {
        if (xrOrigin != null && spawnPoint != null)
        {
            // Get the Camera Offset to maintain proper height
            Transform cameraOffset = xrOrigin.transform.Find("Camera Offset");
            if (cameraOffset != null)
            {
                Debug.Log("Reposition One");
                Vector3 heightAdjustment = new Vector3(0, cameraOffset.localPosition.y, 0);
                // Vector3 heightAdjustment = new Vector3(0, 0, 0);

                xrOrigin.transform.SetPositionAndRotation(spawnPoint.position - heightAdjustment, spawnPoint.rotation);
            }
            else
            {
                Debug.Log("Reposition Two");

                xrOrigin.transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
            }
        }
    }

    // Reset the XR Origin position to origin
    public void ResetXROriginPosition()
    {
        if (xrOrigin != null)
        {
            xrOrigin.transform.position = Vector3.zero;
            xrOrigin.transform.rotation = Quaternion.identity;
        }
    }

    // Called when the application is quitting
    private void OnApplicationQuit()
    {
        // Ensure XR is properly shut down
        if (XRGeneralSettings.Instance != null &&
            XRGeneralSettings.Instance.Manager != null &&
            XRGeneralSettings.Instance.Manager.activeLoader != null)
        {
            XRGeneralSettings.Instance.Manager.StopSubsystems();
            XRGeneralSettings.Instance.Manager.DeinitializeLoader();
        }
    }
}
