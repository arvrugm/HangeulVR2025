using UnityEngine;
using System.Collections;
using System;

public class VRFadeManager : MonoBehaviour
{
    public static VRFadeManager Instance { get; private set; }

    [SerializeField] private Material fadeMaterial;
    private GameObject fadeQuad;
    private MeshRenderer fadeRenderer;

    // Track the fade state
    private bool isFading = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Set up the fade system
            InitializeFadeSystem();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeFadeSystem()
    {
        // Create a quad in front of the camera
        fadeQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        fadeQuad.name = "FadeQuad";
        // DESTROY COLLIDER IMMEDIATELY after creation
        DestroyImmediate(fadeQuad.GetComponent<Collider>());

        // Find the main camera (use Camera.main if it's tagged properly)
        Camera vrCamera = Camera.main;
        if (vrCamera == null)
        {
            vrCamera = FindObjectOfType<Camera>();
        }


        if (vrCamera != null)
        {
            fadeQuad.transform.parent = vrCamera.transform;
            fadeQuad.transform.localPosition = new Vector3(0, 0, 0.02f);
            fadeQuad.transform.localRotation = Quaternion.identity;
            // fadeQuad.transform.localScale = new Vector3(0.032f, 0.018f, 0.01f); // Better fit for VR field of view
        }
        else
        {
            Debug.LogError("No camera found for fade quad!");
        }

        // Set up material
        fadeRenderer = fadeQuad.GetComponent<MeshRenderer>();
        if (fadeMaterial == null)
        {
            // Create a default fade material
            fadeMaterial = new Material(Shader.Find("Unlit/Transparent"));
            fadeMaterial.color = new Color(0, 0, 0, 0); // Start transparent
        }
        fadeRenderer.material = fadeMaterial;



        // Make sure the quad is in front of everything
        fadeRenderer.sortingOrder = 32767; // Highest possible sorting order

        // IMPORTANT: Set the quad to inactive initially
        fadeQuad.SetActive(false);
    }

    // Static methods for easy access
    public static void FadeOut(float duration)
    {
        Debug.Log("FadeOut");
        if (Instance != null && !Instance.isFading)
        {
            Instance.StartCoroutine(Instance.FadeRoutine(0, 1, duration));
        }
    }

    public static void FadeIn(float duration, bool isDelayed = false)
    {
        Debug.Log("FadeIn");

        if (Instance != null && !Instance.isFading)
        {
            Instance.StartCoroutine(Instance.FadeRoutine(1, 0, duration, isDelayed));
        }
    }


    private IEnumerator FadeRoutine(float startAlpha, float endAlpha, float duration, bool isDelayed = false)
    {
        isFading = true;

        // Activate the fade quad
        fadeQuad.SetActive(true);

        // Set starting alpha
        Color currentColor = fadeMaterial.color;
        fadeMaterial.color = new Color(currentColor.r, currentColor.g, currentColor.b, startAlpha);
        if (isDelayed) yield return new WaitForSeconds(15f);
        // Perform the fade
        float elapsedTime = 0;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(startAlpha, endAlpha, elapsedTime / duration);
            fadeMaterial.color = new Color(currentColor.r, currentColor.g, currentColor.b, alpha);
            yield return null;
        }

        // Ensure we reach the exact end value
        fadeMaterial.color = new Color(currentColor.r, currentColor.g, currentColor.b, endAlpha);

        Debug.Log("INI SELESAI");

        // If we faded to transparent, deactivate the quad
        if (endAlpha == 0)
        {
            Debug.Log("INI SELESAI 2");

            fadeQuad.SetActive(false);
        }

        isFading = false;
    }


}