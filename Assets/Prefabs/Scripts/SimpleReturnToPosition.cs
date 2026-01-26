using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class SimpleReturnToPosition : MonoBehaviour
{
    private Vector3 initialPosition;
    private Quaternion initialRotation;
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;

    void Start()
    {
        // Store starting position
        initialPosition = transform.position;
        initialRotation = transform.rotation;

        // Get grab component
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        grabInteractable.selectExited.AddListener(OnReleased);
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        // Start 1 second timer when released
        StartCoroutine(ReturnAfterDelay());
    }

    private IEnumerator ReturnAfterDelay()
    {
        // Wait 1 second
        yield return new WaitForSeconds(1f);

        // Return to starting position
        transform.position = initialPosition;
        transform.rotation = initialRotation;

        // Stop movement
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
    }
}