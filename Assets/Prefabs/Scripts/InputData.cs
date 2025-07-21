// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.XR;
// using UnityEngine.SceneManagement;

// // Enhanced InputData script with proper scene transition handling
// public class InputData : MonoBehaviour
// {
//     [Header("Input Devices")]
//     public InputDevice _rightController;
//     public InputDevice _leftController;

//     [Header("Debug Info")]
//     public bool showDebugLogs = true;

//     private bool isInitialized = false;
//     private Coroutine initCoroutine;

//     void Start()
//     {
//         // Subscribe to scene events for reinitialization
//         SceneManager.sceneLoaded += OnSceneLoaded;
//         SceneManager.sceneUnloaded += OnSceneUnloaded;

//         // Initial device setup
//         StartDeviceInitialization();

//         if (showDebugLogs)
//             Debug.Log("InputData: Started and subscribed to scene events");
//     }

//     void OnDestroy()
//     {
//         // Unsubscribe from scene events
//         SceneManager.sceneLoaded -= OnSceneLoaded;
//         SceneManager.sceneUnloaded -= OnSceneUnloaded;

//         if (showDebugLogs)
//             Debug.Log("InputData: Destroyed and unsubscribed from scene events");
//     }

//     private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
//     {
//         if (showDebugLogs)
//             Debug.Log($"InputData: Scene loaded - {scene.name}, reinitializing devices");

//         // Force reinitialization when scene changes
//         isInitialized = false;
//         StartDeviceInitialization();
//     }

//     private void OnSceneUnloaded(Scene scene)
//     {
//         if (showDebugLogs)
//             Debug.Log($"InputData: Scene unloaded - {scene.name}");

//         // Mark as uninitialized
//         isInitialized = false;
//     }

//     private void StartDeviceInitialization()
//     {
//         // Stop any existing initialization coroutine
//         if (initCoroutine != null)
//         {
//             StopCoroutine(initCoroutine);
//         }

//         initCoroutine = StartCoroutine(InitializeDevicesWithDelay());
//     }

//     private IEnumerator InitializeDevicesWithDelay()
//     {
//         // Wait for XR system to be ready after scene transition
//         yield return new WaitForEndOfFrame();
//         yield return new WaitForSeconds(0.2f);

//         // Try multiple times if needed
//         int attempts = 0;
//         int maxAttempts = 10;

//         while (!isInitialized && attempts < maxAttempts)
//         {
//             InitializeInputDevices();

//             if (!isInitialized)
//             {
//                 if (showDebugLogs)
//                     Debug.Log($"InputData: Initialization attempt {attempts + 1}/{maxAttempts} failed, retrying...");

//                 yield return new WaitForSeconds(0.5f);
//             }

//             attempts++;
//         }

//         if (isInitialized)
//         {
//             if (showDebugLogs)
//                 Debug.Log("InputData: All devices successfully initialized!");
//         }
//         else
//         {
//             Debug.LogError("InputData: Failed to initialize devices after multiple attempts");
//         }
//     }

//     void Update()
//     {
//         // Continuously check if devices are still valid
//         if (!_rightController.isValid || !_leftController.isValid)
//         {
//             if (isInitialized && showDebugLogs)
//                 Debug.Log("InputData: Devices became invalid, reinitializing...");

//             isInitialized = false;
//             InitializeInputDevices();
//         }
//     }

//     private void InitializeInputDevices()
//     {
//         bool rightValid = false;
//         bool leftValid = false;

//         // Initialize right controller
//         if (!_rightController.isValid)
//         {
//             InitializeInputDevice(InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Right, ref _rightController);
//         }
//         rightValid = _rightController.isValid;

//         // Initialize left controller  
//         if (!_leftController.isValid)
//         {
//             InitializeInputDevice(InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Left, ref _leftController);
//         }
//         leftValid = _leftController.isValid;

//         // Mark as initialized only if both controllers are valid
//         isInitialized = rightValid && leftValid;

//         if (showDebugLogs)
//         {
//             Debug.Log($"InputData: Right Controller Valid: {rightValid}, Left Controller Valid: {leftValid}");
//             if (isInitialized)
//                 Debug.Log("InputData: Devices initialization completed successfully");
//         }
//     }

//     private void InitializeInputDevice(InputDeviceCharacteristics inputCharacteristics, ref InputDevice inputDevice)
//     {
//         List<InputDevice> devices = new List<InputDevice>();
//         InputDevices.GetDevicesWithCharacteristics(inputCharacteristics, devices);

//         if (devices.Count > 0)
//         {
//             inputDevice = devices[0];
//             if (showDebugLogs)
//                 Debug.Log($"InputData: Found device - {inputDevice.name} ({inputCharacteristics})");
//         }
//         else
//         {
//             if (showDebugLogs)
//                 Debug.LogWarning($"InputData: No devices found with characteristics: {inputCharacteristics}");
//         }
//     }

//     // Public method to check if input system is ready
//     public bool IsReady()
//     {
//         return isInitialized && _rightController.isValid && _leftController.isValid;
//     }

//     // Public method to force reinitialization (useful for troubleshooting)
//     public void ForceReinitialize()
//     {
//         if (showDebugLogs)
//             Debug.Log("InputData: Force reinitialize requested");

//         isInitialized = false;
//         StartDeviceInitialization();
//     }
// }

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class InputData : MonoBehaviour
{
    public InputDevice _rightController;
    public InputDevice _leftController;
    public InputDevice _HMD;


    void Update()
    {
        if (!_rightController.isValid || !_leftController.isValid || !_HMD.isValid)
            InitializeInputDevices();
    }
    private void InitializeInputDevices()
    {

        if (!_rightController.isValid)
            InitializeInputDevice(InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Right, ref _rightController);
        if (!_leftController.isValid)
            InitializeInputDevice(InputDeviceCharacteristics.Controller | InputDeviceCharacteristics.Left, ref _leftController);
        if (!_HMD.isValid)
            InitializeInputDevice(InputDeviceCharacteristics.HeadMounted, ref _HMD);

    }

    private void InitializeInputDevice(InputDeviceCharacteristics inputCharacteristics, ref InputDevice inputDevice)
    {
        List<InputDevice> devices = new List<InputDevice>();
        //Call InputDevices to see if it can find any devices with the characteristics we're looking for
        InputDevices.GetDevicesWithCharacteristics(inputCharacteristics, devices);

        //Our hands might not be active and so they will not be generated from the search.
        //We check if any devices are found here to avoid errors.
        if (devices.Count > 0)
        {
            inputDevice = devices[0];
        }
    }

}
