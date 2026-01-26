using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PencilStopandStick : MonoBehaviour
{
    [Header("References")]
    public GameObject whiteboardObject;  // Reference to the whiteboard
    public Transform pencilTip;          // Tip of the pencil for drawing

    [Header("Settings")]
    public bool debugMode = false;       // Show debug information

    // Internal state
    private bool isColliding = false;    // Are we currently touching the whiteboard?
    private Vector3 collisionPoint;      // Where we're touching the whiteboard
    private Vector3 collisionNormal;     // Direction of the whiteboard surface
    private Rigidbody rb;                // Pencil's rigidbody
    private UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable; // XR grab component
    private bool isBeingHeld = false;    // Is the pencil being held?

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrabbed);
            grabInteractable.selectExited.AddListener(OnReleased);
        }

        // Configure the pencil's physics
        if (rb != null)
        {
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        }

        // Make sure we have a collider on the pencil
        Collider collider = GetComponent<Collider>();
        if (collider == null)
        {
            Debug.LogWarning("No collider found on pencil. Adding a capsule collider.");
            CapsuleCollider capsule = gameObject.AddComponent<CapsuleCollider>();
            capsule.direction = 2; // Z-axis (forward)
            capsule.radius = 0.01f;
            capsule.height = 0.15f;
        }
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        isBeingHeld = true;
    }

    private void OnReleased(SelectExitEventArgs args)
    {
        isBeingHeld = false;
        isColliding = false;
    }


    // Called when we first touch the whiteboard
    void OnCollisionEnter(Collision collision)
    {
        if (!isBeingHeld) return;

        // Check if we're colliding with the whiteboard or its children
        if (IsWhiteboardOrChild(collision.gameObject))
        {
            // Store the collision information
            ContactPoint contact = collision.GetContact(0);
            collisionPoint = contact.point;
            collisionNormal = contact.normal;
            isColliding = true;

            if (debugMode)
            {
                Debug.Log("Pencil hit whiteboard at: " + collisionPoint);
                Debug.DrawRay(collisionPoint, collisionNormal * 0.1f, Color.red, 3f);
            }

            // You can call your drawing method here
            // DrawOnWhiteboard(collisionPoint);
        }
    }

    // Called each frame while we're touching the whiteboard
    void OnCollisionStay(Collision collision)
    {
        if (!isBeingHeld || !isColliding) return;

        if (IsWhiteboardOrChild(collision.gameObject))
        {
            // Get the latest contact point for drawing
            ContactPoint contact = collision.GetContact(0);
            Vector3 currentPoint = contact.point;

            // Calculate the direction we're trying to move from the original collision point
            Vector3 moveDirection = currentPoint - collisionPoint;

            // Project this movement along the collision plane
            Vector3 projectedMovement = Vector3.ProjectOnPlane(moveDirection, collisionNormal);

            // Check if we're trying to push into the whiteboard
            Plane whiteboardPlane = new Plane(collisionNormal, collisionPoint);
            Vector3 pencilPosition = pencilTip != null ? pencilTip.position : transform.position;
            float distanceFromPlane = whiteboardPlane.GetDistanceToPoint(pencilPosition);

            if (distanceFromPlane < 0)
            {
                // We're pushing into the whiteboard - prevent it
                Vector3 correction = -collisionNormal * distanceFromPlane;
                transform.position += correction;

                // Stop physics velocity going into the board
                if (rb != null)
                {
                    // Only cancel velocity in the direction of the normal
                    Vector3 velocityIntoBoard = Vector3.Project(rb.linearVelocity, collisionNormal);
                    rb.linearVelocity -= velocityIntoBoard;
                }
            }

            // You can call your drawing method here for continuous drawing
            // DrawOnWhiteboard(currentPoint);
        }
    }

    // Called when we stop touching the whiteboard
    void OnCollisionExit(Collision collision)
    {
        if (IsWhiteboardOrChild(collision.gameObject))
        {
            isColliding = false;

            if (debugMode)
            {
                // Debug.Log("Pencil left whiteboard");
            }
        }
    }

    // Helper method to check if an object is the whiteboard or its child
    private bool IsWhiteboardOrChild(GameObject obj)
    {
        if (whiteboardObject == null) return false;

        // Check if this is the whiteboard or a child of it
        Transform current = obj.transform;
        while (current != null)
        {
            if (current.gameObject == whiteboardObject)
            {
                return true;
            }
            current = current.parent;
        }
        return false;
    }

    // Integrate your existing drawing method here
    /*
    private void DrawOnWhiteboard(Vector3 position)
    {
        // Call your drawing method
    }
    */

    void Update()
    {
        // Display debug visualization if enabled
        if (debugMode && isColliding)
        {
            Debug.DrawRay(collisionPoint, collisionNormal * 0.1f, Color.yellow);
        }
    }



}
