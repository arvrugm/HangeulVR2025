using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaceableObject : MonoBehaviour
{
    public string groundObjectName = "Floor";
    [Header("Materials")]
    public Material redMaterial;    // Assign red material
    public Material greenMaterial;  // Assign green material

    private Renderer objectRenderer;
    private Material originalMaterial;
    private bool isGrounded = false;
    private bool isPlaced = false;
    public string rendererChildName = "";


    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer == null && !string.IsNullOrEmpty(rendererChildName))
        {
            Transform childTransform = transform.Find(rendererChildName);
            if (childTransform != null)
            {
                objectRenderer = childTransform.GetComponent<Renderer>();
                Debug.Log("Renderer found in child: " + rendererChildName);
            }
            else
            {
                Debug.Log("Ndak Ketemu");
            }
        }
        {
            Debug.Log("Object Rendered Is Not Found");
        }

        if (objectRenderer != null)
        {
            originalMaterial = objectRenderer.material;
            // Auto-load materials from Resources folder
            LoadMaterials();
            if (!isPlaced)
            {
                SetMaterial(redMaterial); // Start with red
            }
        }
        else
        {
            Debug.Log("Object Renderer Null");
        }

        if (GetComponent<Collider>() == null)
        {
            Debug.LogError("PlaceableObject needs a Collider component!");
        }

        // Add rigidbody if it doesn't exist (needed for trigger detection)
        if (GetComponent<Rigidbody>() == null)
        {
            Rigidbody rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true; // Prevent physics interference
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if the collider's gameobject name matches
        if (other.gameObject.name == groundObjectName)
        {
            bool wasGrounded = isGrounded;
            isGrounded = true;

            if (isGrounded != wasGrounded)
            {
                SetMaterial(greenMaterial);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Check if the collider's gameobject name matches
        if (other.gameObject.name == groundObjectName)
        {
            bool wasGrounded = isGrounded;
            isGrounded = false;

            if (isGrounded != wasGrounded)
            {
                SetMaterial(redMaterial);
            }
        }
    }

    void SetMaterial(Material mat)
    {
        if (objectRenderer != null && mat != null)
        {
            objectRenderer.material = mat;
        }
    }

    public bool CanBePlaced()
    {
        return isGrounded;
    }

    public bool IsPlaced()
    {
        return isPlaced;
    }
    public void SetGrounded(bool grounded)
    {
        isGrounded = grounded;
    }

    public void SetPlaced(bool placed)
    {
        isPlaced = placed;
    }

    public void RotateObject(Vector3 degree)
    {
        transform.Rotate(degree);
    }

    public void RestoreOriginalMaterial()
    {
        if (objectRenderer != null && originalMaterial != null)
        {
            objectRenderer.material = originalMaterial;
        }
    }




    private void LoadMaterials()
    {
        // Load red material
        if (redMaterial == null)
        {
            redMaterial = Resources.Load<Material>("Materials/Red");
            if (redMaterial == null)
                Debug.LogError("Red material not found at Resources/Red");
        }

        // Load green material
        if (greenMaterial == null)
        {
            greenMaterial = Resources.Load<Material>("Materials/Green");
            if (greenMaterial == null)
                Debug.LogError("Green material not found at Resources/Green");
        }
    }


}
