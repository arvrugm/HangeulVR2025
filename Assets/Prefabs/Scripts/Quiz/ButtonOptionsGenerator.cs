using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonOptionsGenerator : MonoBehaviour
{
    // Start is called before the first frame updat[Header("Button Settings")]
    [SerializeField] private Color buttonColor = new Color(0.2f, 0.2f, 0.2f);
    [SerializeField] private Color buttonHoverColor = new Color(0.3f, 0.3f, 0.3f);
    [SerializeField] private Color buttonSelectedColor = new Color(0.3f, 0.3f, 0.3f);
    [SerializeField] private Color buttonPressedColor = new Color(0.3f, 0.3f, 0.3f);

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Color textColor = Color.black;

    [SerializeField] private TMP_FontAsset defaultFont;
    [SerializeField] private Vector2 buttonSize = new Vector2(30, 30);
    private float fontSize = 8;
    [SerializeField] private float spacing = 20f; // Space between buttons
    [SerializeField] private bool verticalLayout = true; // True for vertical layout, false for horizontal

    /// <summary>
    /// Generates option buttons as children of the TextAndSoundAnswer GameObject
    /// </summary>
    /// <param name="optionTexts">Array of texts for each option button</param>
    /// <param name="onOptionSelected">Action that gets called with the selected option index (0-based)</param>
    public void GenerateOptionButtons(string[] optionTexts, string[] soundOptionTexts, Action<int> onOptionSelected, float fontSizeParams = 8, Vector2? buttonSizeParams = null, float spacingParams = 20f)
    {

        Debug.Log("Generate Question");

        if (buttonSizeParams != null)
        {
            buttonSize = (Vector2)buttonSizeParams;
        }
        fontSize = fontSizeParams;
        spacing = spacingParams;
        // Find required GameObjects
        GameObject answerObj = GameObject.Find("Answer");
        if (answerObj == null)
        {
            Debug.LogError("GameObject 'Answer' not found!");
            return;
        }

        Transform textAndSoundAnswerTransform = answerObj.transform.Find("TextAndSoundAnswers");
        if (textAndSoundAnswerTransform == null)
        {
            Debug.LogError("Child GameObject 'TextAndSoundAnswer' not found under 'Answer'!");
            return;
        }

        // Clear any existing option buttons
        foreach (Transform child in textAndSoundAnswerTransform)
        {
            if (child.name.StartsWith("OptionButton_"))
            {
                Destroy(child.gameObject);
            }
        }

        // Create a container for buttons if it doesn't exist
        GameObject buttonsContainer = textAndSoundAnswerTransform.Find("OptionsContainer")?.gameObject;
        if (buttonsContainer == null)
        {
            buttonsContainer = new GameObject("OptionsContainer");
            buttonsContainer.transform.SetParent(textAndSoundAnswerTransform, false);

            // Add RectTransform to container
            RectTransform containerRect = buttonsContainer.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0.5f, 0);
            containerRect.anchorMax = new Vector2(0.5f, 0);
            containerRect.pivot = new Vector2(0.5f, 0);

            // Adjust position based on your layout needs
            containerRect.anchoredPosition = new Vector2(0, 50);

            // Add layout group component based on orientation
            if (verticalLayout)
            {
                VerticalLayoutGroup layoutGroup = buttonsContainer.AddComponent<VerticalLayoutGroup>();
                layoutGroup.spacing = spacing;
                layoutGroup.childAlignment = TextAnchor.MiddleCenter;
                layoutGroup.childForceExpandWidth = true;
                layoutGroup.childForceExpandHeight = false;
            }
            else
            {
                HorizontalLayoutGroup layoutGroup = buttonsContainer.AddComponent<HorizontalLayoutGroup>();
                layoutGroup.spacing = spacing;
                layoutGroup.childAlignment = TextAnchor.MiddleCenter;

                // layoutGroup.childForceExpandWidth = false;
                // layoutGroup.childForceExpandHeight = true;
                layoutGroup.childControlWidth = false;  // Key addition - don't let layout control width
                layoutGroup.childControlHeight = false;
            }
        }

        // Create buttons
        for (int i = 0; i < optionTexts.Length; i++)
        {
            int optionIndex = i; // Capture for lambda
            string buttonText = optionTexts[i];

            // Create button GameObject
            GameObject buttonObj = new GameObject($"OptionButton_{i}");
            RectTransform rectTransform = buttonObj.AddComponent<RectTransform>();
            buttonObj.transform.SetParent(buttonsContainer.transform, false);


            // Set size
            rectTransform.sizeDelta = buttonSize;

            // Add Image component (background)
            Image buttonImage = buttonObj.AddComponent<Image>();
            // Fix 1: RGB values should be between 0-1, not 0-255
            buttonImage.color = new Color(236f / 255f, 236f / 255f, 236f / 255f);

            // Fix 2: Resources.Load path doesn't include "Resources/" in the path
            buttonImage.sprite = Resources.Load<Sprite>("Textures/round7");

            // buttonImage.preserveAspect = true;

            // Add Button component
            Button button = buttonObj.AddComponent<Button>();
            button.targetGraphic = buttonImage;


            // Set up color transition
            ColorBlock colors = button.colors;
            colors.normalColor = buttonColor;
            colors.highlightedColor = buttonHoverColor;
            colors.selectedColor = buttonSelectedColor;
            colors.pressedColor = buttonPressedColor;
            button.colors = colors;

            // Create the text GameObject as a child
            GameObject textObj = new GameObject("ButtonText");
            RectTransform textRectTransform = textObj.AddComponent<RectTransform>();
            textObj.transform.SetParent(buttonObj.transform, false);

            // Configure text RectTransform to fill the button
            textRectTransform.anchorMin = Vector2.zero;
            textRectTransform.anchorMax = Vector2.one;
            textRectTransform.offsetMin = Vector2.zero;
            textRectTransform.offsetMax = Vector2.zero;

            // Add TextMeshProUGUI component
            TextMeshProUGUI tmpText = textObj.AddComponent<TextMeshProUGUI>();
            tmpText.text = buttonText;
            tmpText.color = textColor;
            tmpText.font = defaultFont;
            tmpText.fontSize = fontSize;
            tmpText.alignment = TextAlignmentOptions.Center;

            // Set up the click event
            button.onClick.AddListener(() =>
            {
                if (onOptionSelected != null)
                {
                    onOptionSelected.Invoke(optionIndex);
                    if (!soundOptionTexts.IsNullOrEmpty())
                    {
                        PlaySoundFromPath(soundOptionTexts[optionIndex]);
                    }
                }
                Debug.Log($"Selected option {optionIndex}");
            });
        }

        // Adjust container size based on content
        if (buttonsContainer.TryGetComponent<RectTransform>(out RectTransform containerRectTransform))
        {
            float totalSize = optionTexts.Length * buttonSize.y + (optionTexts.Length - 1) * spacing;
            if (verticalLayout)
            {
                containerRectTransform.sizeDelta = new Vector2(buttonSize.x, totalSize);
            }
            else
            {
                totalSize = optionTexts.Length * buttonSize.x + (optionTexts.Length - 1) * spacing;
                containerRectTransform.sizeDelta = new Vector2(totalSize, buttonSize.y);
            }
        }
    }



    private void PlaySoundFromPath(string soundPath, Action onComplete = null)
    {
        StartCoroutine(LoadAndPlaySound(soundPath, onComplete));
    }

    private IEnumerator LoadAndPlaySound(string soundPath, Action onComplete)
    {
        // Extract the filename without extension or path
        string filename = System.IO.Path.GetFileNameWithoutExtension(soundPath);

        // Get the correct path for Resources.Load
        // Remove the path prefix up to Resources/ and the file extension
        string resourcePath = soundPath;

        // If the path contains "Resources/", extract only what comes after
        int resourcesIndex = resourcePath.IndexOf("Resources/");
        if (resourcesIndex >= 0)
        {
            resourcePath = resourcePath.Substring(resourcesIndex + 10); // +10 to skip "Resources/"
        }

        // Remove the file extension if present
        resourcePath = System.IO.Path.ChangeExtension(resourcePath, null);

        // For example, converts "Assets/Hanguel/Resources/Sounds/a.wav" to "Sounds/a"
        // or just uses "a" if the full path isn't in the expected format

        // Try to load the audio clip
        AudioClip clip = Resources.Load<AudioClip>(resourcePath);

        // If we couldn't load using the path, try just the filename as a fallback
        if (clip == null)
        {
            clip = Resources.Load<AudioClip>(filename);

            if (clip == null)
            {
                Debug.LogError($"Could not load audio clip at path: {resourcePath} or with name: {filename}");

                // Call the completion callback even if we couldn't play the sound
                onComplete?.Invoke();
                yield break;
            }
        }

        // Assign and play the clip
        audioSource.clip = clip;
        audioSource.Play();

        // Wait for the sound to finish playing
        yield return new WaitForSeconds(clip.length);

        // Execute the callback
        onComplete?.Invoke();
    }

}
