using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

public class QuestInputMapper : MonoBehaviour
{
    [Header("Target Scripts to Call")]
    public LeftControllerModalSesi2Script targetScript; // Drag the script component here

    [Header("Button Settings")]
    public bool detectLeftController = true;
    public bool detectRightController = false;

    // Private variables
    private InputDevice leftController;
    private InputDevice rightController;
    private bool wasYPressed = false;
    private bool wasXPressed = false;
    private bool wasThumbstickPressed = false;

    void Start()
    {
        // Get VR controllers
        GetControllers();
    }

    void Update()
    {
        // Update controllers if not found
        if (!leftController.isValid || !rightController.isValid)
        {
            GetControllers();
        }

        if (detectLeftController && leftController.isValid)
        {
            CheckLeftControllerButtons();
        }

        if (detectRightController && rightController.isValid)
        {
            CheckRightControllerButtons();
        }
    }

    void GetControllers()
    {
        var devices = new List<InputDevice>();

        // Get left controller
        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);
        if (devices.Count > 0)
            leftController = devices[0];

        // Get right controller
        devices.Clear();
        InputDevices.GetDevicesAtXRNode(XRNode.RightHand, devices);
        if (devices.Count > 0)
            rightController = devices[0];
    }

    void CheckLeftControllerButtons()
    {
        // Y Button (Secondary Button)
        bool yPressed;
        if (leftController.TryGetFeatureValue(CommonUsages.secondaryButton, out yPressed))
        {
            if (yPressed && !wasYPressed)
            {
                OnYButtonPressed();
            }
            wasYPressed = yPressed;
        }

        // X Button (Primary Button)
        bool xPressed;
        if (leftController.TryGetFeatureValue(CommonUsages.primaryButton, out xPressed))
        {
            if (xPressed && !wasXPressed)
            {
                OnXButtonPressed();
            }
            wasXPressed = xPressed;
        }

        // Thumbstick Click
        bool thumbstickPressed;
        if (leftController.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out thumbstickPressed))
        {
            if (thumbstickPressed && !wasThumbstickPressed)
            {
                OnThumbstickPressed();
            }
            wasThumbstickPressed = thumbstickPressed;
        }

        // Menu Button
        bool menuPressed;
        if (leftController.TryGetFeatureValue(CommonUsages.menuButton, out menuPressed))
        {
            if (menuPressed)
            {
                OnMenuButtonPressed();
            }
        }
    }

    void CheckRightControllerButtons()
    {
        // A Button (Primary Button)
        bool aPressed;
        if (rightController.TryGetFeatureValue(CommonUsages.primaryButton, out aPressed))
        {
            if (aPressed)
            {
                OnAButtonPressed();
            }
        }

        // B Button (Secondary Button)
        bool bPressed;
        if (rightController.TryGetFeatureValue(CommonUsages.secondaryButton, out bPressed))
        {
            if (bPressed)
            {
                OnBButtonPressed();
            }
        }
    }

    // === BUTTON EVENTS - CALL YOUR FUNCTIONS HERE ===

    void OnYButtonPressed()
    {
        Debug.Log("Y Button Pressed!");

        // Call function in another script
        if (targetScript != null)
        {
            // Example: If your target script has a method called "ShowPopup"
            targetScript.OnClickButtonController();

            // Or if you know the specific script type:
            // PopupManager popup = targetScript as PopupManager;
            // if (popup != null) popup.ShowPopup();
        }
    }

    void OnXButtonPressed()
    {
        Debug.Log("X Button Pressed!");

        if (targetScript != null)
        {
            targetScript.SendMessage("HidePopup", SendMessageOptions.DontRequireReceiver);
        }
    }

    void OnThumbstickPressed()
    {
        Debug.Log("Thumbstick Clicked!");

        if (targetScript != null)
        {
            targetScript.SendMessage("TogglePopup", SendMessageOptions.DontRequireReceiver);
        }
    }

    void OnMenuButtonPressed()
    {
        Debug.Log("Menu Button Pressed!");

        if (targetScript != null)
        {
            targetScript.SendMessage("OpenMenu", SendMessageOptions.DontRequireReceiver);
        }
    }

    void OnAButtonPressed()
    {
        Debug.Log("A Button Pressed!");
    }

    void OnBButtonPressed()
    {
        Debug.Log("B Button Pressed!");
    }
}

// === EXAMPLE TARGET SCRIPT ===
// This is an example of the script you want to call functions from

public class PopupManager : MonoBehaviour
{
    [Header("Popup Settings")]
    public GameObject popup;

    public void ShowPopup()
    {
        Debug.Log("ShowPopup called from Y button!");
        if (popup != null)
            popup.SetActive(true);
    }

    public void HidePopup()
    {
        Debug.Log("HidePopup called from X button!");
        if (popup != null)
            popup.SetActive(false);
    }

    public void TogglePopup()
    {
        Debug.Log("TogglePopup called from Thumbstick!");
        if (popup != null)
            popup.SetActive(!popup.activeSelf);
    }

    public void OpenMenu()
    {
        Debug.Log("OpenMenu called from Menu button!");
        // Your menu logic here
    }
}