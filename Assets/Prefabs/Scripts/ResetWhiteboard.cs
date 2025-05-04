using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ResetWhiteboard : MonoBehaviour
{
    [SerializeField] private string pencilTag = "PencilTip";
    [SerializeField] private UnityEvent onButtonPressed;

    private void OnTriggerEnter(Collider other)
    {
        // Check if the pencil tip entered the button's trigger area
        if (other.CompareTag(pencilTag))
        {
            // Invoke the button press event
            onButtonPressed.Invoke();
            Debug.Log("Reset Whiteboard");
        }
    }
}
