using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HanguelButtonGenerator : MonoBehaviour
{
    [Header("UI Setup")]
    [SerializeField] private Transform parentContainer; // Your PlayButtonsVowel container
    [SerializeField] private GameObject buttonPrefab; // Your PlayButton prefab

    [Header("Layout Settings")]
    public int buttonsPerRow = 1;
    public float spacing = 10f;

    [Header("Hangul Data")]
    public List<HangulData> hangulCharacters = new List<HangulData>();

    private List<GameObject> generatedInstances = new List<GameObject>();
    private List<Button> generatedButtons = new List<Button>();
    private List<TextMeshProUGUI> generatedText = new List<TextMeshProUGUI>();

    private AudioSource audioSource;
    private HangulDrawerWithGuidence hangulDrawerWithGuidenceClass;




    public void Setup(AudioSource audioSourceParam, HangulDrawerWithGuidence hangulDrawerWithGuidenceClassParam)
    {
        audioSource = audioSourceParam;
        hangulDrawerWithGuidenceClass = hangulDrawerWithGuidenceClassParam;
        // Clear existing buttons
        ClearExistingButtons();

        for (int i = 0; i < hangulCharacters.Count; i++)
        {
            // Create button instance
            GameObject buttonInstance = Instantiate(buttonPrefab, parentContainer);
            buttonInstance.SetActive(false);
            generatedInstances.Add(buttonInstance);

            // Setup the hangul text
            SetupHangulText(buttonInstance, hangulCharacters[i]);

            // Setup button click event
            SetupButtonClick(buttonInstance, i);

            //Store reference
            TextMeshProUGUI textComponent = buttonInstance.GetComponentInChildren<TextMeshProUGUI>();
            generatedText.Add(textComponent);

            // Store reference
            Button buttonComponent = buttonInstance.GetComponentInChildren<Button>();
            if (GameManager.Instance.currentUserGameData.IsCharacterLearned(hangulCharacters[i].hangulWord))
            {
                ColorBlock buttonCurrentColor = buttonComponent.colors;
                buttonCurrentColor.normalColor = new Color(0.33725f, 0.89019f, 0.30588f);
                buttonCurrentColor.selectedColor = new Color(0.33725f, 0.89019f, 0.30588f);
                buttonComponent.colors = buttonCurrentColor;
                // Get the Image component (the play icon)
                Image iconImage = buttonComponent.transform.GetChild(0).GetComponent<Image>();

                // Option 1: Change to a checkmark sprite
                iconImage.sprite = Resources.Load<Sprite>("Textures/checkwhite"); // Your checkmark sprite

            }
            generatedButtons.Add(buttonComponent);
        }

        // Setup layout (optional - if using Grid Layout Group)
        SetupLayout();
    }

    void SetupHangulText(GameObject buttonInstance, HangulData data)
    {
        // Find the text component (you'll need to add this to your prefab)
        TextMeshProUGUI textComponent = buttonInstance.GetComponentInChildren<TextMeshProUGUI>();

        if (textComponent != null)
        {
            textComponent.text = data.hangulWord;
        }
        else
        {
            Debug.LogError("No TextMeshProUGUI found in button prefab!");
        }
    }

    void SetupButtonClick(GameObject buttonInstance, int index)
    {
        Button button = buttonInstance.GetComponentInChildren<Button>();
        if (button != null)
        {
            // Remove existing listeners and add new one
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => OnHangulButtonClick(index, button));
        }
    }

    void OnHangulButtonClick(int index, Button button)
    {
        if (index < hangulCharacters.Count)
        {
            HangulData selectedData = hangulCharacters[index];

            // Play sound, start drawing, etc.
            PlayHangulSound(selectedData.soundPath, onComplete: () =>
            {
                if (GameManager.Instance.currentUserGameData.IsCharacterLearned(selectedData.hangulWord))
                {
                    StartDrawing(selectedData, button, false);
                }
                else
                {
                    StartDrawing(selectedData, button, true);
                }
            });
        }
    }
    public void OnShowGameObject()
    {


        for (int i = 0; i < hangulCharacters.Count; i++)
        {
            if (i < generatedInstances.Count && i < generatedText.Count)
            {
                Debug.Log($"Setting button {i} active");
                generatedText[i].alpha = 0f;
                generatedInstances[i].SetActive(true);
                generatedText[i].DOFade(1f, 1f).SetEase(Ease.InQuint);
            }
            else
            {
                Debug.Log($"Index {i} out of bounds!");
            }
        }
    }

    void SetupLayout()
    {
        // Add Grid Layout Group if not exists
        GridLayoutGroup gridLayout = parentContainer.GetComponent<GridLayoutGroup>();
        if (gridLayout == null)
        {
            gridLayout = parentContainer.gameObject.AddComponent<GridLayoutGroup>();
        }
        gridLayout.cellSize = new Vector2(40, 80);
        gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayout.constraintCount = buttonsPerRow;
        gridLayout.spacing = new Vector2(spacing, spacing);
        gridLayout.childAlignment = TextAnchor.MiddleCenter;
    }

    void ClearExistingButtons()
    {
        foreach (Transform child in parentContainer)
        {
            DestroyImmediate(child.gameObject);
        }
        generatedText.Clear();
        generatedButtons.Clear();
        generatedInstances.Clear();
    }

    // Your existing methods
    void PlayHangulSound(string soundPath, Action onComplete = null)
    {
        PlaySoundHanguel.Instance.PlaySoundFromPath(soundPath, audioSource, onComplete);

    }
    void StartDrawing(HangulData data, Button button, bool isPlayedCollectPoint = true)
    {
        hangulDrawerWithGuidenceClass.PlayHanguel(data.strokes, () =>
          {
              if (isPlayedCollectPoint)
              {
                  PlaySoundHanguel.Instance.PlaySoundFromPath("Resources/Hanguel/Sounds/collectCoinSound.wav", audioSource);
                  GameManager.Instance.CompleteLesson(data.hangulWord);

                  ColorBlock buttonCurrentColor = button.colors;
                  buttonCurrentColor.normalColor = new Color(0.33725f, 0.89019f, 0.30588f);
                  buttonCurrentColor.selectedColor = new Color(0.33725f, 0.89019f, 0.30588f);

                  button.colors = buttonCurrentColor;
                  Image iconImage = button.transform.GetChild(0).GetComponent<Image>();
                  Color currentColor = iconImage.color;
                  currentColor.a = 0f;
                  iconImage.color = currentColor;
                  iconImage.sprite = Resources.Load<Sprite>("Textures/checkwhite");
                  iconImage.DOFade(1, 1).SetEase(Ease.OutQuint);
              }
          });


    }
}
