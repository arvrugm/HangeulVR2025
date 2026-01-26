using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit; // Required for XR controller input
using System; // For Action events

public class VRPenDrawer : MonoBehaviour
{

    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    private UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor currentInteractor;
    private bool isGrabbed = false;

    // Store original movement type
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType originalMovementType;

    void Start()
    {
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        originalMovementType = grabInteractable.movementType;

        grabInteractable.selectEntered.AddListener(OnGrabbed);
        grabInteractable.selectExited.AddListener(OnReleased);
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        isGrabbed = true;
        currentInteractor = (UnityEngine.XR.Interaction.Toolkit.Interactors.XRBaseInteractor)args.interactorObject;

        // Disable XR Grab movement, we'll handle it manually
        grabInteractable.movementType = UnityEngine.XR.Interaction.Toolkit.Interactables.XRBaseInteractable.MovementType.Kinematic;
        rb.isKinematic = false; // Keep physics active for collisions
    }

    void OnReleased(SelectExitEventArgs args)
    {
        isGrabbed = false;
        currentInteractor = null;

        // Restore original movement
        grabInteractable.movementType = originalMovementType;

    }

    void FixedUpdate()
    {
        if (isGrabbed && currentInteractor != null)
        {
            Transform controllerTransform = currentInteractor.GetAttachTransform(grabInteractable);
            if (controllerTransform != null)
            {
                // Get the custom attach point
                Transform customAttachPoint = grabInteractable.attachTransform;

                if (customAttachPoint != null)
                {
                    // Calculate the offset from pencil center to attach point
                    Vector3 attachOffset = customAttachPoint.position - transform.position;
                    Quaternion attachRotationOffset = Quaternion.Inverse(transform.rotation) * customAttachPoint.rotation;

                    // Calculate where the pencil center should be so that the attach point aligns with controller
                    Vector3 targetPencilPosition = controllerTransform.position - attachOffset;
                    Quaternion targetPencilRotation = controllerTransform.rotation * Quaternion.Inverse(attachRotationOffset);

                    // Move the pencil
                    rb.MovePosition(Vector3.Lerp(transform.position, targetPencilPosition, Time.fixedDeltaTime * 35f));
                    rb.MoveRotation(Quaternion.Slerp(transform.rotation, targetPencilRotation, Time.fixedDeltaTime * 35f));
                }
                else
                {
                    // Fallback if no custom attach point is set
                    rb.MovePosition(Vector3.Lerp(transform.position, controllerTransform.position, Time.fixedDeltaTime * 35f));
                    rb.MoveRotation(Quaternion.Slerp(transform.rotation, controllerTransform.rotation, Time.fixedDeltaTime * 35f));
                }
            }
        }
    }
    // This method contains the core stabilization logic using raycasting



}