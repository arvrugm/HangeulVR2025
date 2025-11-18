using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HanguelButtonGenerator : MonoBehaviour
{
    [Header("UI Setup")]
    [SerializeField] private Transform parentContainer; // Your PlayButtonsVowel container
    [SerializeField] private GameObject buttonPrefab; // Your PlayButton prefab

    [SerializeField] private GameObject continuousPrefab;

    [SerializeField] private GameObject imageCombinationParameterPrefab;

    [Header("Layout Settings")]
    public int buttonsPerRow = 1;
    public float spacing = 10f;

    [Header("Hangul Data")]
    private List<HangulData> hangulCharacters = new List<HangulData>();

    private List<GameObject> parameterGeneratedInstances = new List<GameObject>();
    private List<CanvasGroup> parameterGeneratedCanvasGroup = new List<CanvasGroup>();
    private List<GameObject> generatedInstances = new List<GameObject>();
    private List<Button> generatedButtons = new List<Button>();
    private List<TextMeshProUGUI> generatedText = new List<TextMeshProUGUI>();

    private List<Image> backgroundImageHanguels = new List<Image>();


    private AudioSource audioSource;
    private HangulDrawerWithGuidence hangulDrawerWithGuidenceClass;

    public Action<bool> checkAllHanguelsLearned;
    public Action<int, bool, Action> continuousHanguelLearnedInRow;

    public Action<string> imageAttachmentPath;


    public Action specialHanguelKonsonanData;

    private int learnedCount = 0;

    private bool isFinishCreateXParameter = false;
    private bool isCreatingYParameter = true;

    private bool isShowingFirstHanguelContinuous = true;

    private int currentLoopData = 1;

    private int loopShowingContinouousHanguel = 0;
    private int loopShowingParameterContinouousHanguel = 0;

    private int numberOfXParameter;
    private int numberOfYParameter;

    public void Setup(AudioSource audioSourceParam, HangulDrawerWithGuidence hangulDrawerWithGuidenceClassParam)
    {
        audioSource = audioSourceParam;
        hangulDrawerWithGuidenceClass = hangulDrawerWithGuidenceClassParam;
    }


    public void GenerateContinuousButtonsWithParameter(List<HangulData> listHanguelDataParams, List<string> xParameterPath, List<string> yParameterPath)
    {
        hangulCharacters = listHanguelDataParams;
        numberOfXParameter = xParameterPath.Count;
        numberOfYParameter = yParameterPath.Count;
        loopShowingContinouousHanguel = 0;

        hangulDrawerWithGuidenceClass.ClearAllStrokes();

        if (!isFinishCreateXParameter)
        {
            for (int i = 0; i < xParameterPath.Count; i++)
            {
                GameObject parameterInstance = Instantiate(imageCombinationParameterPrefab, parentContainer);
                parameterInstance.SetActive(false);
                parameterGeneratedInstances.Add(parameterInstance);
                CanvasGroup canvasComponent = parameterInstance.GetComponent<CanvasGroup>();
                parameterGeneratedCanvasGroup.Add(canvasComponent);

                if (i == 0)
                {
                    parameterInstance.GetComponent<Image>().color = new Color(0, 0, 0, 0);
                    parameterInstance.transform.GetChild(0).GetComponent<Image>().color = new Color(0, 0, 0, 0);
                }
                else
                {

                    if (i < Mathf.CeilToInt(xParameterPath.Count / 2f))
                    {
                        parameterInstance.GetComponent<Image>().color = new Color(0.9686f, 0.79215f, 0.67450f); // Orange
                    }
                    else
                    {
                        parameterInstance.GetComponent<Image>().color = new Color(0.74117f, 0.83921f, 0.9333f); // Blue
                    }


                    parameterInstance.transform.GetChild(0).GetComponent<Image>().sprite = Resources.Load<Sprite>(xParameterPath[i]);
                }



            }
            isFinishCreateXParameter = true;
        }
        for (int i = 1; i <= hangulCharacters.Count; i++)
        {

            if (isCreatingYParameter)
            {
                GameObject parameterInstance = Instantiate(imageCombinationParameterPrefab, parentContainer);
                parameterInstance.SetActive(false);
                CanvasGroup canvasComponent = parameterInstance.GetComponent<CanvasGroup>();
                parameterGeneratedCanvasGroup.Add(canvasComponent);
                parameterInstance.GetComponent<Image>().color = new Color(0.7725f, 0.8784f, 0.7019f); // Green
                int getIndexYParam = Mathf.FloorToInt(i / (xParameterPath.Count - 1));
                parameterInstance.transform.GetChild(0).GetComponent<Image>().sprite = Resources.Load<Sprite>(yParameterPath[getIndexYParam]);
                parameterGeneratedInstances.Add(parameterInstance);
                isCreatingYParameter = false;
                i--;
            }
            else
            {


                // Create button instance
                GameObject buttonInstance = Instantiate(continuousPrefab, parentContainer);
                buttonInstance.SetActive(false);
                Image imageComponent = buttonInstance.GetComponent<Image>();
                backgroundImageHanguels.Add(imageComponent);

                generatedInstances.Add(buttonInstance);
                Debug.Log(i);
                // Debug.Log(i / currentLoopData);
                // Debug.Log(Mathf.CeilToInt(xParameterPath.Count / 2f));
                // Debug.Log(i / currentLoopData < Mathf.CeilToInt(xParameterPath.Count / 2f));
                int indexForColoring = i - 1;
                if (indexForColoring % (xParameterPath.Count - 1) < Mathf.FloorToInt(xParameterPath.Count / 2f))
                {
                    imageComponent.color = new Color(0.9686f, 0.79215f, 0.67450f, 0); // Orange
                }
                else
                {
                    imageComponent.color = new Color(0.74117f, 0.83921f, 0.9333f, 0); // Blue
                }

                // Setup the hangul text
                SetupHangulText(buttonInstance, hangulCharacters[i - 1], fontSize: 20);

                // Setup button click event
                SetupButtonClick(buttonInstance, i - 1, true);

                //Store reference
                TextMeshProUGUI textComponent = buttonInstance.GetComponentInChildren<TextMeshProUGUI>();
                generatedText.Add(textComponent);

                if (GameManager.Instance.currentUserGameData.IsCharacterLearned(hangulCharacters[i - 1].hangulWord))
                {
                    learnedCount++;
                }
                if (i / currentLoopData == xParameterPath.Count - 1)
                {
                    isCreatingYParameter = true;
                    currentLoopData += 1;
                }

            }
        }
        SetupLayout();
    }

    public void GenerateButtons(List<HangulData> listHanguelDataParams)
    {

        // Clear existing buttons
        ClearExistingButtons();
        hangulCharacters = listHanguelDataParams;
        hangulDrawerWithGuidenceClass.ClearAllStrokes();


        for (int i = 0; i < hangulCharacters.Count; i++)
        {
            // Create button instance
            GameObject buttonInstance = Instantiate(buttonPrefab, parentContainer);
            buttonInstance.SetActive(false);
            generatedInstances.Add(buttonInstance);

            // Setup the hangul text
            SetupHangulText(buttonInstance, hangulCharacters[i]);

            // Setup button click event
            SetupButtonClick(buttonInstance, i, false);

            //Store reference
            TextMeshProUGUI textComponent = buttonInstance.GetComponentInChildren<TextMeshProUGUI>();
            generatedText.Add(textComponent);

            // Store reference
            Button buttonComponent = buttonInstance.GetComponentInChildren<Button>();
            if (GameManager.Instance.currentUserGameData.IsCharacterLearned(hangulCharacters[i].hangulWord))
            {

                learnedCount++;

                // Check if all complete
                if (learnedCount >= hangulCharacters.Count)
                {
                    checkAllHanguelsLearned?.Invoke(true);
                }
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

    void SetupHangulText(GameObject buttonInstance, HangulData data, float fontSize = 36)
    {
        // Find the text component (you'll need to add this to your prefab)
        TextMeshProUGUI textComponent = buttonInstance.GetComponentInChildren<TextMeshProUGUI>();

        if (textComponent != null)
        {
            textComponent.text = data.hangulWord;
            textComponent.fontSize = fontSize;
        }
        else
        {
            Debug.LogError("No TextMeshProUGUI found in button prefab!");
        }
    }

    void SetupButtonClick(GameObject buttonInstance, int index, bool isContinuousHanguelGeneratorType)
    {
        Button button;
        if (isContinuousHanguelGeneratorType)
        {
            button = buttonInstance.GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            //For Testing
            // button.onClick.AddListener(() => OnHangulClickedTesting(index));
            button.onClick.AddListener(() => OnHangulClicked(index));

        }
        else
        {

            button = buttonInstance.GetComponentInChildren<Button>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => OnHangulButtonClick(index, button));

        }


    }

    void OnHangulClicked(int index)
    {

        if (index < hangulCharacters.Count)
        {
            HangulData selectedData = hangulCharacters[index];

            // Play sound, start drawing, etc.
            PlayHangulSound(selectedData.soundPath, onComplete: () =>
            {
                if (GameManager.Instance.currentUserGameData.IsCharacterLearned(selectedData.hangulWord))
                {

                    StartDrawingContinuous(selectedData, index, false);
                    // StartDrawingContinuousTesting(selectedData, index, false);
                    GameManager.Instance.AddScore(selectedData.coinBonus - 3);

                }
                else
                {

                    StartDrawingContinuous(selectedData, index, true);
                    // StartDrawingContinuousTesting(selectedData, index, true);
                    GameManager.Instance.AddScore(selectedData.coinBonus);

                }
            });
        }

    }
    void OnHangulClickedTesting(int index)
    {

        if (index < hangulCharacters.Count)
        {
            HangulData selectedData = hangulCharacters[index];

            // Play sound, start drawing, etc.
            if (GameManager.Instance.currentUserGameData.IsCharacterLearned(selectedData.hangulWord))
            {

                // StartDrawingContinuous(selectedData, index, false);
                StartDrawingContinuousTesting(selectedData, index, false);

            }
            else
            {

                // StartDrawingContinuous(selectedData, index, true);
                StartDrawingContinuousTesting(selectedData, index, true);

            }
        }

    }

    void OnHangulButtonClick(int index, Button button)
    {
        if (index < hangulCharacters.Count)
        {
            HangulData selectedData = hangulCharacters[index];

            if (selectedData.hangulWord == "ㅇ")
            {
                if (selectedData.imagePath.Contains("ImageLearningFundamental"))
                {
                    imageAttachmentPath.Invoke(selectedData.imagePath);
                }

                if (!GameManager.Instance.currentUserGameData.IsCharacterLearned(selectedData.hangulWord))
                {
                    learnedCount++;

                    // Check if all complete
                    if (learnedCount >= hangulCharacters.Count)
                    {
                        checkAllHanguelsLearned?.Invoke(true);
                    }
                    specialHanguelKonsonanData?.Invoke();
                    PlaySoundHanguel.Instance.PlaySoundFromPath("Resources/Hanguel/Sounds/collectCoinSound.wav", audioSource);
                    GameManager.Instance.CompleteLesson(selectedData.hangulWord);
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
                    GameManager.Instance.AddScore(selectedData.coinBonus);

                    return;
                }
                else
                {
                    GameManager.Instance.AddScore(selectedData.coinBonus - 3);

                    specialHanguelKonsonanData?.Invoke();
                    return;
                }
            }

            if (selectedData.imagePath.Contains("ImageLearningFundamental"))
            {
                imageAttachmentPath.Invoke(selectedData.imagePath);
            }



            // Play sound, start drawing, etc.
            PlayHangulSound(selectedData.soundPath, onComplete: () =>
            {
                if (GameManager.Instance.currentUserGameData.IsCharacterLearned(selectedData.hangulWord))
                {
                    GameManager.Instance.AddScore(selectedData.coinBonus - 3);

                    StartDrawing(selectedData, button, false);
                }
                else
                {
                    GameManager.Instance.AddScore(selectedData.coinBonus);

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
    public void OnHideGameObject()
    {


        for (int i = 0; i < hangulCharacters.Count; i++)
        {
            if (i < generatedInstances.Count && i < generatedText.Count)
            {
                Debug.Log($"Setting button {i} active");
                generatedText[i].alpha = 0f;
                generatedInstances[i].SetActive(false);
            }
            else
            {
                Debug.Log($"Index {i} out of bounds!");
            }
        }
    }


    private int GetMappingValue(int learnedCount)
    {
        int baseIncrement = numberOfXParameter - 1;

        for (int tier = 1; tier <= numberOfYParameter; tier++)
        {
            int threshold = baseIncrement * tier;
            if (learnedCount < threshold)
            {
                // Return previous tier (or 0 for first tier)
                return tier == 1 ? 0 : baseIncrement * (tier - 1);
            }
        }

        // If exceeded all tiers, return the last tier
        return baseIncrement * numberOfYParameter;
    }

    // Your main logic becomes:

    public void OnShowGameObjectContinuous(bool isFirstCheckingHanguelLearned = false)
    {
        if (learnedCount != 0 && isFirstCheckingHanguelLearned)
        {
            Debug.Log("Number of learn Count: " + learnedCount);
            int mapping = GetMappingValue(learnedCount);
            Debug.Log("Number of Mapping: " + mapping);
            continuousHanguelLearnedInRow?.Invoke(mapping, true, () => { });
        }

        while (loopShowingContinouousHanguel <= learnedCount)
        {

            if (isShowingFirstHanguelContinuous)
            {
                for (int i = 0; i <= numberOfXParameter; i++)
                {

                    if (i < numberOfXParameter - 1)
                    {
                        generatedText[loopShowingContinouousHanguel].alpha = 0f;
                        generatedInstances[loopShowingContinouousHanguel].SetActive(true);
                        if (loopShowingContinouousHanguel < learnedCount)
                        {
                            generatedText[loopShowingContinouousHanguel].DOFade(1f, 1f).SetEase(Ease.InQuint);
                            backgroundImageHanguels[loopShowingContinouousHanguel].DOFade(1f, 1).SetEase(Ease.InQuint);
                        }
                        else
                        {
                            generatedText[loopShowingContinouousHanguel].DOFade(.8f, 1f).SetEase(Ease.InQuint);
                            backgroundImageHanguels[loopShowingContinouousHanguel].DOFade(.2f, 1).SetEase(Ease.InQuint);
                        }

                        loopShowingContinouousHanguel += 1;
                    }

                    parameterGeneratedInstances[loopShowingParameterContinouousHanguel].SetActive(true);
                    parameterGeneratedCanvasGroup[loopShowingParameterContinouousHanguel].DOFade(1, 1).SetEase(Ease.InQuint);
                    loopShowingParameterContinouousHanguel += 1;
                }
                isShowingFirstHanguelContinuous = false;

            }
            else
            {

                for (int i = 1; i < numberOfXParameter; i++)
                {

                    generatedText[loopShowingContinouousHanguel].alpha = 0f;
                    generatedInstances[loopShowingContinouousHanguel].SetActive(true);
                    if (loopShowingContinouousHanguel < learnedCount)
                    {
                        generatedText[loopShowingContinouousHanguel].DOFade(1f, 1f).SetEase(Ease.InQuint);
                        backgroundImageHanguels[loopShowingContinouousHanguel].DOFade(1f, 1).SetEase(Ease.InQuint);
                    }
                    else
                    {
                        generatedText[loopShowingContinouousHanguel].DOFade(.8f, 1f).SetEase(Ease.InQuint);
                        backgroundImageHanguels[loopShowingContinouousHanguel].DOFade(.2f, 1).SetEase(Ease.InQuint);
                    }
                    loopShowingContinouousHanguel += 1;
                }
                parameterGeneratedInstances[loopShowingParameterContinouousHanguel].SetActive(true);
                parameterGeneratedCanvasGroup[loopShowingParameterContinouousHanguel].DOFade(1, 1).SetEase(Ease.InQuint);
                loopShowingParameterContinouousHanguel += 1;
            }
        }


    }

    void SetupLayout(bool isFirstContinuousHanguelWithParameter = false)
    {
        if (isFirstContinuousHanguelWithParameter) buttonsPerRow = 2;
        // Add Grid Layout Group if not exists
        GridLayoutGroup gridLayout = parentContainer.GetComponent<GridLayoutGroup>();
        if (gridLayout == null)
        {
            gridLayout = parentContainer.gameObject.AddComponent<GridLayoutGroup>();
        }
        gridLayout.cellSize = new Vector2(40, 40);
        gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        gridLayout.constraintCount = buttonsPerRow;
        gridLayout.spacing = new Vector2(spacing, spacing);
        gridLayout.childAlignment = TextAnchor.MiddleCenter;
    }

    public void ClearExistingButtons()
    {
        for (int i = parentContainer.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(parentContainer.GetChild(i).gameObject);
        }
        learnedCount = 0;
        loopShowingParameterContinouousHanguel = 0;
        currentLoopData = 1;
        loopShowingContinouousHanguel = 0;
        isFinishCreateXParameter = false;
        isCreatingYParameter = true;

        isShowingFirstHanguelContinuous = true;
        generatedText.Clear();
        generatedButtons.Clear();
        generatedInstances.Clear();
        parameterGeneratedInstances.Clear();
        parameterGeneratedCanvasGroup.Clear();
        backgroundImageHanguels.Clear();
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
                  learnedCount++;

                  // Check if all complete
                  if (learnedCount >= hangulCharacters.Count)
                  {
                      checkAllHanguelsLearned?.Invoke(true);
                  }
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


    void StartDrawingContinuous(HangulData data, int index, bool isPlayedCollectPoint = true)
    {

        hangulDrawerWithGuidenceClass.PlayHanguel(data.strokes, () =>
         {
             if (isPlayedCollectPoint)
             {

                 learnedCount++;
                 // Check if all complete
                 if (learnedCount <= hangulCharacters.Count && learnedCount == loopShowingContinouousHanguel)
                 {
                     continuousHanguelLearnedInRow?.Invoke(loopShowingContinouousHanguel, false, () =>
                     {
                         OnShowGameObjectContinuous();

                     });
                 }
                 PlaySoundHanguel.Instance.PlaySoundFromPath("Resources/Hanguel/Sounds/collectCoinSound.wav", audioSource);
                 GameManager.Instance.CompleteLesson(data.hangulWord);
                 generatedText[index].DOFade(1f, .25f).SetEase(Ease.InQuint);
                 backgroundImageHanguels[index].DOFade(1f, .25f).SetEase(Ease.InQuint);
             }
         });
    }

    void StartDrawingContinuousTesting(HangulData data, int index, bool isPlayedCollectPoint = true)
    {
        if (isPlayedCollectPoint)
        {

            learnedCount++;
            // Check if all complete
            if (learnedCount <= hangulCharacters.Count && learnedCount == loopShowingContinouousHanguel)
            {
                continuousHanguelLearnedInRow?.Invoke(learnedCount, false, () =>
                {
                    OnShowGameObjectContinuous();

                });
            }
            PlaySoundHanguel.Instance.PlaySoundFromPath("Resources/Hanguel/Sounds/collectCoinSound.wav", audioSource);
            GameManager.Instance.CompleteLesson(data.hangulWord);
            generatedText[index].DOFade(1f, .25f).SetEase(Ease.InQuint);
            backgroundImageHanguels[index].DOFade(1f, .25f).SetEase(Ease.InQuint);
        }


    }



}
