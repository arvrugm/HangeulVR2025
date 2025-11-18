using UnityEngine;
using UnityEngine.XR;

[RequireComponent(typeof(InputData))]
public class DisplayInputData : MonoBehaviour
{
    [Header("Input Settings")]
    public bool showDebugLogs = true;

    [Header("Button States")]
    private bool wasYPressed = false;
    private bool wasXPressed = false;
    public static DisplayInputData Instance { get; private set; }
    public InputData _inputData;
    bool wasGripPressed = false;
    bool wasAPressed = false;
    bool wasTriggerPressed = false;
    private void Start()
    {
        _inputData = GetComponent<InputData>();

        if (showDebugLogs)
            Debug.Log("DisplayInputData: Started and got InputData component");
    }

    void Update()
    {
        // Check if InputData is ready before trying to read input
        if (_inputData == null)
        {
            if (showDebugLogs)
                Debug.LogWarning("DisplayInputData: InputData component is null");
            return;
        }



        HandleLeftControllerInput();
        // Add right controller input handling if needed
        // HandleRightControllerInput();
    }
    private void HandleLeftControllerInput()
    {
        // VR Controller Input
        bool yPressed;
        if (_inputData._leftController.TryGetFeatureValue(CommonUsages.secondaryButton, out yPressed))
        {
            if (yPressed && !wasYPressed)
            {
                OnYButtonPressed();
            }
            wasYPressed = yPressed;
        }

        bool xPressed;
        if (_inputData._leftController.TryGetFeatureValue(CommonUsages.primaryButton, out xPressed))
        {
            if (xPressed && !wasXPressed)
            {
                OnXButtonPressed();
            }
            wasXPressed = xPressed;
        }

        bool gripPressed;
        if (_inputData._rightController.TryGetFeatureValue(CommonUsages.gripButton, out gripPressed))
        {
            if (gripPressed && !wasGripPressed)
            {
                ObjectController.Instance.RotateObject();
            }
            wasGripPressed = gripPressed;
        }

        bool triggerPressed;
        if (_inputData._rightController.TryGetFeatureValue(CommonUsages.triggerButton, out triggerPressed))
        {
            if (triggerPressed && !wasTriggerPressed)
            {
                ObjectController.Instance.HandleInput();
            }
            wasTriggerPressed = triggerPressed;
        }

        bool aPressed;
        if (_inputData._rightController.TryGetFeatureValue(CommonUsages.primaryButton, out aPressed))
        {
            if (aPressed && !wasAPressed)
            {
                ObjectController.Instance.onSelectPlacedItem(true);

            }
            wasAPressed = aPressed;
        }

        // KEYBOARD TESTING - Add this part
        // Spacebar simulates Y button
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("Spacebar pressed - simulating Y button");
            OnYButtonPressed();
        }

        // X key simulates X button  
        if (Input.GetKeyDown(KeyCode.X))
        {
            Debug.Log("X key pressed - simulating X button");
            OnXButtonPressed();
        }
    }
    private void OnYButtonPressed()
    {
        if (showDebugLogs)
            Debug.Log("DisplayInputData: Y Button Pressed!");

        // Use singleton reference to call your modal script
        if (LeftControllerModalSesi2Script.Instance != null)
        {
            LeftControllerModalSesi2Script.Instance.OnClickButtonController();
        }
        else
        {
            Debug.LogWarning("DisplayInputData: LeftControllerModalSesi2Script.Instance is null!");
        }
    }

    private void OnXButtonPressed()
    {
        if (showDebugLogs)
            Debug.Log("DisplayInputData: X Button Pressed!");

        // Add other functionality here if needed
    }

    // Public method to manually test input (useful for debugging)
    [System.Obsolete("For debugging only")]
    public void TestYButtonPress()
    {
        OnYButtonPressed();
    }
}


// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.XR;
// using TMPro;

// [RequireComponent(typeof(InputData))]
// public class DisplayInputData : MonoBehaviour
// {


//     public LeftControllerModalSesi2Script leftControllerModalSesi2Script;
//     private bool wasYPressed = false;
//     private InputData _inputData;

//     private void Start()
//     {
//         _inputData = GetComponent<InputData>();
//     }
//     // Update is called once per frame
//     void Update()
//     {
//         bool yPressed;

//         if (_inputData._leftController.TryGetFeatureValue(CommonUsages.secondaryButton, out yPressed))
//         {
//             if (yPressed && !wasYPressed)
//             {
//                 leftControllerModalSesi2Script.OnClickButtonController();
//             }
//             wasYPressed = yPressed;
//         }

//     }
// }
