using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BitWave_Labs.AnimatedTextReveal;
using DG.Tweening;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;



public class QuizModalScript : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private SimpleBackgroundMusic simpleBackgroundMusic;

    [SerializeField] private RectTransform canvasRect;


    private RectTransform modalButtonRect;
    private QuizManager quizManager;

    private OCRController ocrController;

    [SerializeField] private Camera screenshotCamera;
    [SerializeField] private WhiteBoard whiteBoard;

    // Quiz Main Controller Variables
    private CurrentTypeQuiz currentTypeQuiz = CurrentTypeQuiz.none;
    private int currentIndexQuiz = 0;
    private string currentQuizAnswer = "";
    private int currentQuizCoin = 0;
    private int? selectedIndexButtonOption = null;

    private PlaySoundFromPath playSoundFromPath;
    private bool finishSelectAnswer = false;
    [SerializeField] GameObject questionGameObject;
    [SerializeField] GameObject answerGameObject;

    [SerializeField] TextMeshProUGUI errorOCRMessage;

    [SerializeField] GameObject FailInformation;

    [SerializeField] Button textButtonPlay;

    [SerializeField] private RectTransform backgroundModalButtonRect;

    [SerializeField] private TextMeshProUGUI instructionText;
    [SerializeField] private TextMeshProUGUI indicatorText;

    [SerializeField] private TextMeshProUGUI resultText;

    [SerializeField] private GameObject coinGetting;
    private int totalCoins = 0;
    private TextMeshProUGUI coinText;




    [SerializeField] private TextMeshProUGUI titleTMP;
    [SerializeField] private TextMeshProUGUI textQuestion;


    [SerializeField] private GameObject soundQuestion;
    [SerializeField] private GameObject drawingQuestion;

    [SerializeField] private GameObject drawingQuestionWhiteboardAttachmentGameObject;
    [SerializeField] private Image imageQuestion;



    private Button buttonPlaySoundQuestion;
    private Image imageSoundQuestion;
    private TextMeshProUGUI hangulWordSoundQuestion;

    private TextMeshProUGUI hangulDrawingQuestion;



    [SerializeField] private AudioSource audioSource;

    [SerializeField] private Button buttonModal;

    [SerializeField] private Image backgroundModalButton;
    private TextMeshProUGUI tmpTextButton;
    [SerializeField] private GameObject textAnimationObject;
    [SerializeField] private TextMeshProUGUI subtitleTMP;

    [SerializeField] private GameObject textAndSoundAnswer;

    [SerializeField] private int nextLevelData;
    [SerializeField] private string nextSceneName;

    [SerializeField] private string quizDataName;

    private bool isRecordingVoice = false;

    private ButtonOptionsGenerator buttonGenerator;

    private string answerSoundHanguel = "";
    private string answerImageHanguel = "";


    private Image drawingQuestionWhiteboardAttachment;

    private VoiceRecorderKoreanSpeech voiceRecorderKoreanSpeech;

    private ButtonMode buttonMode = ButtonMode.Initial;
    private bool isProcessingImageQuestion = false;

    private int chanceToTrySoundQuestion = 0;
    private int chanceToTryImageQuestion = 0;
    private int currentQuestionNumber = 0;
    private int currentCorrectNumber = 0;
    private int currentWrongNumber = 0;

    private int numberOfQuestion = 0;


    [SerializeField] private bool isLastQuizModul = false;
    [SerializeField] private SpawnActivatorScript spawnActivatorScript;


    public void ShowQuestionMultipleChoice(string question, string[] options, string[] soundOptions, bool isImageQuestionType = false)
    {
        if (isImageQuestionType)
        {
            imageQuestion.sprite = Resources.Load<Sprite>(question);
        }
        else
        {
            textQuestion.text = question;

        }

        Debug.Log("Total Options are" + options.Count());
        // Generate option buttons
        buttonGenerator.GenerateOptionButtons(answerGameObject: answerGameObject, optionTexts: options, soundOptionTexts: soundOptions, fontSizeParams: 20f, onOptionSelected: (selectedIndex) =>
        {

            selectedIndexButtonOption = selectedIndex;
            Debug.Log("Selected Index: " + selectedIndexButtonOption);
            if (selectedIndexButtonOption != null)
            {
                buttonModal.interactable = true;
            }


        });
    }


    private AnimateText textAnimationScript;

    void Awake()
    {

        SetUpQuizConfiguration();
        SetUpMultipleChoiceQuestion();
        SetUpSoundPlayerManager();
        SetUpSoundQuestion();
        SetUpDrawingQuestion();
    }

    void Start()
    {



    }

    // Update is called once per frame
    void Update()
    {

    }

    private void SetUpQuizConfiguration()
    {
        tmpTextButton = buttonModal.GetComponentInChildren<TextMeshProUGUI>();
        modalButtonRect = buttonModal.GetComponent<RectTransform>();
        quizManager = gameObject.AddComponent<QuizManager>();

        coinText = coinGetting.transform.GetChild(0).GetComponent<TextMeshProUGUI>();

    }

    private void SetUpMultipleChoiceQuestion()
    {
        buttonGenerator = textAndSoundAnswer.GetComponent<ButtonOptionsGenerator>();
    }

    private void SetUpSoundQuestion()
    {
        if (soundQuestion == null) return;

        imageSoundQuestion = soundQuestion.transform.GetChild(3).GetComponent<Image>();
        buttonPlaySoundQuestion = soundQuestion.GetComponentInChildren<Button>();
        hangulWordSoundQuestion = soundQuestion.transform.Find("KoreanWord")?.GetComponent<TextMeshProUGUI>();
        GameObject voiceRecognitionGameObject = GameObject.Find("VoiceRecognition");
        voiceRecorderKoreanSpeech = voiceRecognitionGameObject.GetComponent<VoiceRecorderKoreanSpeech>();
    }

    private void SetUpDrawingQuestion()
    {
        ocrController = gameObject.AddComponent<OCRController>();
        ocrController.screenshotCamera = screenshotCamera;
        ocrController.SetupOCR();
        hangulDrawingQuestion = drawingQuestion.transform.Find("KoreanWord")?.GetComponent<TextMeshProUGUI>();
        drawingQuestionWhiteboardAttachment = drawingQuestionWhiteboardAttachmentGameObject.transform.Find("Image")?.GetComponent<Image>();
    }

    private void SetUpSoundPlayerManager()
    {
        playSoundFromPath = gameObject.AddComponent<PlaySoundFromPath>();
        playSoundFromPath.audioSource = audioSource;
    }


    public void OnButtonTapped(bool isFromImage = false)
    {
        Debug.Log("Button Mode: " + buttonMode);
        if (buttonMode == ButtonMode.Initial)
        {
            quizManager.OnGetDataQuiz(quizDataName);
            Color targetColor = tmpTextButton.color;
            backgroundModalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
            tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
                .OnComplete(() =>
                {
                    textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
                    textAnimationScript.OnNextAnimation();
                    subtitleTMP.alignment = TextAlignmentOptions.TopGeoAligned;
                    buttonModal.gameObject.SetActive(false);
                    tmpTextButton.text = "Mulai";
                    backgroundModalButtonRect.anchoredPosition = new Vector3(0, -20, 0);
                    tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 1f), 1f);
                    modalButtonRect.DOSizeDelta(new Vector2(100, 50), 1f).SetEase(Ease.OutQuint);
                    buttonModal.gameObject.SetActive(true);
                    buttonMode = ButtonMode.StartQuiz;


                });
        }
        else if (buttonMode == ButtonMode.StartQuiz)
        {
            StartQuiz();

        }
        else if (buttonMode == ButtonMode.DoingQuiz)
        {
            if (finishSelectAnswer)
            {
                if (isFromImage == false)
                {
                    NextQuiz();
                }
            }
            else
            {
                CheckAnswer();
            }
        }
        else if (buttonMode == ButtonMode.TryAgainQuiz)
        {
            TryAgainQuiz();
        }
        else if (buttonMode == ButtonMode.Finish)
        {
            FinishQuiz();
        }
        else
        {
            if (isLastQuizModul)
            {
                OnEndingLastQuizModul();
            }
            else
            {

                OnEndingQuiz();
            }
        }
    }




    private void StartQuiz()
    {

        Vector2 endSizeCanvas = new(200, 135); // 100, 100
        Vector2 endPositionTitle = new(0, 17); // 0,0
        Vector2 endPositionCanvas = new(0, 13.7f); // 0, -45.3
        Vector2 endPositionButton = new(0, -49.3f); // 0,0
        Vector2 endSizeButton = new(250, 45); // 100, 50
        Vector2 endSizeBackground = new(270, 100); // 100, 50


        modalButtonRect.DOSizeDelta(new Vector2(0, 0), 1f).SetEase(Ease.OutQuint);
        buttonModal.gameObject.SetActive(false);
        subtitleTMP.gameObject.SetActive(false);
        canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {

                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, .3f).SetEase(Ease.OutQuint);
                buttonModal.gameObject.SetActive(false);
                backgroundModalButtonRect.anchoredPosition = endPositionButton;

                modalButtonRect.DOSizeDelta(endSizeButton, 1f).SetEase(Ease.OutQuint);
                backgroundModalButton.rectTransform.DOSizeDelta(endSizeBackground, .5f).SetEase(Ease.OutQuint);

                buttonModal.gameObject.SetActive(true);
                NextQuiz();
                indicatorText.text = $"Soal {currentQuestionNumber}/{numberOfQuestion}<br><b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}";
                indicatorText.gameObject.SetActive(true);

            });
        buttonMode = ButtonMode.DoingQuiz;
    }

    private void TryAgainQuiz()
    {
        SetUpMultipleChoiceQuestion();
        FailInformation.gameObject.SetActive(false);
        currentCorrectNumber = 0;
        currentWrongNumber = 0;
        currentQuestionNumber = 0;
        numberOfQuestion = 0;
        currentIndexQuiz = 0;
        instructionText.gameObject.SetActive(false);
        answerGameObject.SetActive(true);
        questionGameObject.SetActive(true);
        resultText.gameObject.SetActive(false);
        coinGetting.gameObject.SetActive(false);
        buttonModal.interactable = false;

        NextQuiz();
        indicatorText.text = $"Soal {currentQuestionNumber}/{numberOfQuestion}<br><b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}";
        indicatorText.gameObject.SetActive(true);
        buttonMode = ButtonMode.DoingQuiz;



    }





    private void NextQuiz()
    {


        List<QuizItem> quizItems = quizManager.quizItems;
        numberOfQuestion = quizItems.Count();

        if (currentIndexQuiz < quizItems.Count)
        {
            ColorBlock buttonModalColor = buttonModal.colors;
            buttonModalColor.normalColor = new Color(0.83137f, 0.4666f, 0.10588f);
            buttonModal.colors = buttonModalColor;
            if (quizItems[currentIndexQuiz] is TextMultipleChoiceQuiz)
            {
                instructionText.gameObject.SetActive(false);
                bool isImageQuestionType = false;
                buttonModal.interactable = false;
                ColorBlock buttonColors = buttonModal.colors;
                buttonColors.selectedColor = new Color(0.83137f, 0.4666f, 0.10588f);
                buttonModal.colors = buttonColors;
                tmpTextButton.text = "Cek";
                finishSelectAnswer = false;



                if (quizItems[currentIndexQuiz].id.Contains("image"))
                {
                    isImageQuestionType = true;
                    imageQuestion.gameObject.SetActive(true);
                }
                else
                {
                    textQuestion.gameObject.SetActive(true);
                }
                textAndSoundAnswer.SetActive(true);
                drawingQuestion.SetActive(false);
                soundQuestion.SetActive(false);
                currentTypeQuiz = CurrentTypeQuiz.multipleChoice;
                TextMultipleChoiceQuiz multipleChoiceQuiz = quizItems[currentIndexQuiz] as TextMultipleChoiceQuiz;
                if (multipleChoiceQuiz.id.Contains("sound"))
                {
                    textButtonPlay.gameObject.SetActive(true);
                    textButtonPlay.onClick.AddListener(() =>
                    {
                        OnPlayTextButton(multipleChoiceQuiz.questionSound);

                    });

                }
                if (multipleChoiceQuiz.instruction.Length != 0)
                {
                    instructionText.text = "<b><color=red>Note</color></b> : " + multipleChoiceQuiz.instruction;
                    instructionText.gameObject.SetActive(true);
                }
                currentQuizCoin = multipleChoiceQuiz.scoreValue;
                currentQuizAnswer = multipleChoiceQuiz.correctAnswerIndex.ToString();
                ShowQuestionMultipleChoice(multipleChoiceQuiz.questionText, multipleChoiceQuiz.answerOptions, multipleChoiceQuiz.answerSounds, isImageQuestionType: isImageQuestionType);
            }
            else if (quizItems[currentIndexQuiz] is SoundVoiceQuiz)
            {
                chanceToTrySoundQuestion = 0;
                instructionText.gameObject.SetActive(false);
                buttonModal.interactable = true;
                ColorBlock buttonColors = buttonModal.colors;
                buttonColors.selectedColor = new Color(0.83137f, 0.4666f, 0.10588f);
                buttonModal.colors = buttonColors;
                tmpTextButton.text = "Record";
                finishSelectAnswer = false;
                textQuestion.gameObject.SetActive(false);
                imageQuestion.gameObject.SetActive(false);
                textButtonPlay.gameObject.SetActive(false);
                textButtonPlay.onClick.RemoveAllListeners();

                textAndSoundAnswer.SetActive(false);
                drawingQuestion.SetActive(false);
                soundQuestion.SetActive(true);
                currentTypeQuiz = CurrentTypeQuiz.sound;
                SoundVoiceQuiz soundQuestionData = quizItems[currentIndexQuiz] as SoundVoiceQuiz;
                if (soundQuestionData.id.Contains("image"))
                {
                    hangulWordSoundQuestion.gameObject.SetActive(false);
                    buttonPlaySoundQuestion.transform.localPosition = new Vector3(-37, -5, 0);
                    imageSoundQuestion.gameObject.SetActive(true);
                    imageSoundQuestion.sprite = Resources.Load<Sprite>(soundQuestionData.imagePath);


                }
                else
                {
                    imageSoundQuestion.gameObject.SetActive(false);

                    buttonPlaySoundQuestion.transform.localPosition = new Vector3(-37, 5, 0);

                    hangulWordSoundQuestion.gameObject.SetActive(true);

                    hangulWordSoundQuestion.text = soundQuestionData.expectedVoiceResponse;
                }
                buttonPlaySoundQuestion.onClick.AddListener(() =>
                {
                    playSoundFromPath.Play(soundQuestionData.audioClipPath);
                });

                currentQuizCoin = soundQuestionData.scoreValue;

                answerSoundHanguel = soundQuestionData.expectedVoiceResponse;


            }
            else
            {
                Debug.Log("Halooooo");
                chanceToTryImageQuestion = 0;
                buttonModal.interactable = false;
                tmpTextButton.text = "...";
                finishSelectAnswer = false;
                instructionText.gameObject.SetActive(false);
                textQuestion.gameObject.SetActive(false);
                imageQuestion.gameObject.SetActive(false);
                textAndSoundAnswer.SetActive(false);
                drawingQuestion.SetActive(true);
                soundQuestion.SetActive(false);
                textButtonPlay.gameObject.SetActive(false);
                whiteBoard.ResetWhiteboard();
                textButtonPlay.onClick.RemoveAllListeners();
                currentTypeQuiz = CurrentTypeQuiz.image;
                ImageDrawingQuiz imageDrawingQuizData = quizItems[currentIndexQuiz] as ImageDrawingQuiz;
                hangulDrawingQuestion.text = imageDrawingQuizData.expectedCharacter;
                hangulDrawingQuestion.fontSize = 27;
                Color currentColor = drawingQuestionWhiteboardAttachment.color; // Get the current color
                currentColor.a = 0f;                       // Set the alpha component to 0
                drawingQuestionWhiteboardAttachment.color = currentColor;
                drawingQuestionWhiteboardAttachment.sprite = Resources.Load<Sprite>(imageDrawingQuizData.imagePath);
                drawingQuestionWhiteboardAttachmentGameObject.SetActive(true);
                drawingQuestionWhiteboardAttachment.rectTransform.sizeDelta = new Vector2(imageDrawingQuizData.imageRelativeWidth, imageDrawingQuizData.imageRelativeHeight);
                currentColor.a = 1f;                       // Set the alpha component to 0
                drawingQuestionWhiteboardAttachment.color = currentColor;
                Debug.Log("Expected Character: " + imageDrawingQuizData.expectedCharacter);
                answerImageHanguel = imageDrawingQuizData.expectedCharacter;
                currentQuizCoin = imageDrawingQuizData.scoreValue;

            }



            currentIndexQuiz += 1;


        }

        currentQuestionNumber += 1;
        indicatorText.text = $"Soal {currentQuestionNumber}/{numberOfQuestion}<br><b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}";




    }

    private async void CheckAnswer()
    {

        if (finishSelectAnswer || isProcessingImageQuestion)
        {
            return; // Prevent multiple executions
        }
        else
        {
            if (currentTypeQuiz == CurrentTypeQuiz.multipleChoice)
            {
                if (selectedIndexButtonOption != null && selectedIndexButtonOption.ToString() == currentQuizAnswer)
                {
                    Debug.Log("Button Generator Length: " + buttonGenerator.buttons.Count());
                    ColorBlock colors = buttonGenerator.buttons[selectedIndexButtonOption ?? 0].colors;
                    colors.normalColor = Color.green;
                    colors.disabledColor = Color.green;
                    buttonGenerator.buttons[selectedIndexButtonOption ?? 0].colors = colors;
                    playSoundFromPath.Play("Hanguel/Sounds/correctSound");
                    currentTypeQuiz = CurrentTypeQuiz.none;

                    foreach (Button button in buttonGenerator.buttons)
                    {
                        button.interactable = false;
                    }
                    ColorBlock buttonColors = buttonModal.colors;
                    buttonColors.selectedColor = Color.green;
                    buttonColors.normalColor = Color.green;
                    totalCoins += currentQuizCoin;
                    currentCorrectNumber += 1;
                    buttonModal.colors = buttonColors;
                    tmpTextButton.text = "Next";
                    finishSelectAnswer = true;

                }
                else
                {
                    ColorBlock colors = buttonGenerator.buttons[selectedIndexButtonOption ?? 0].colors;
                    colors.normalColor = Color.red;
                    colors.disabledColor = Color.red;
                    buttonGenerator.buttons[selectedIndexButtonOption ?? 0].colors = colors;
                    playSoundFromPath.Play("Hanguel/Sounds/wrongSound");
                    currentTypeQuiz = CurrentTypeQuiz.none;

                    foreach (Button button in buttonGenerator.buttons)
                    {
                        button.interactable = false;
                    }

                    ColorBlock buttonColors = buttonModal.colors;
                    buttonColors.selectedColor = Color.red;
                    buttonColors.normalColor = Color.red;
                    currentWrongNumber += 1;
                    buttonModal.colors = buttonColors;
                    tmpTextButton.text = "Next";
                    finishSelectAnswer = true;




                }
                indicatorText.text = $"Soal {currentQuestionNumber}/{numberOfQuestion}<br><b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}";

            }
            else if (currentTypeQuiz == CurrentTypeQuiz.sound)
            {
                if (isRecordingVoice)
                {
                    simpleBackgroundMusic.PlayTwoSounds("BackgroundSounds/bird", "BackgroundSounds/wind");

                    backgroundModalButton.DOFade(0, .1f);
                    tmpTextButton.fontSize = 20;
                    ColorBlock buttonColorsLoading = buttonModal.colors;
                    buttonColorsLoading.selectedColor = new Color(0.83137f, 0.4666f, 0.10588f);
                    buttonModal.colors = buttonColorsLoading;
                    buttonModal.interactable = false;
                    tmpTextButton.text = "Loading...";
                    tmpTextButton.color = Color.black;
                    isRecordingVoice = false;



                    // bool isCorrectResult = await voiceQuestionRecognition.OnStopRecord(keyAnswer: answerSoundHanguel, similarityThreshold: 0.8f);
                    var (isCorrectResult, similarityScore) = await voiceRecorderKoreanSpeech.OnRecordButtonClick(keyAnswer: answerSoundHanguel, threshold: 0.8f);

                    if (isCorrectResult == true && isCorrectResult != null)
                    {
                        buttonModal.interactable = true;

                        tmpTextButton.fontSize = 20;
                        ColorBlock buttonColorsCorrect = buttonModal.colors;
                        buttonColorsCorrect.selectedColor = Color.green;
                        buttonColorsCorrect.normalColor = Color.green;
                        totalCoins += currentQuizCoin;
                        buttonModal.colors = buttonColorsCorrect;
                        tmpTextButton.text = "Next";
                        tmpTextButton.color = Color.white;
                        currentCorrectNumber += 1;
                        indicatorText.text = $"Soal {currentQuestionNumber}/{numberOfQuestion}<br><b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}";
                        playSoundFromPath.Play("Hanguel/Sounds/correctSound");
                        currentTypeQuiz = CurrentTypeQuiz.none;
                        finishSelectAnswer = true;
                    }
                    else if (chanceToTrySoundQuestion == 2)
                    {
                        buttonModal.interactable = true;

                        tmpTextButton.fontSize = 20;
                        ColorBlock buttonColorsFalse = buttonModal.colors;
                        buttonColorsFalse.selectedColor = Color.red;
                        buttonColorsFalse.normalColor = Color.red;
                        buttonModal.colors = buttonColorsFalse;
                        tmpTextButton.text = "Next";
                        tmpTextButton.color = Color.white;
                        currentWrongNumber += 1;
                        indicatorText.text = $"Soal {currentQuestionNumber}/{numberOfQuestion}<br><b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}";
                        playSoundFromPath.Play("Hanguel/Sounds/wrongSound");
                        finishSelectAnswer = true;
                        currentTypeQuiz = CurrentTypeQuiz.none;

                    }
                    else
                    {
                        buttonModal.interactable = true;
                        tmpTextButton.fontSize = 20;
                        ColorBlock buttonColorsFalse = buttonModal.colors;
                        buttonColorsFalse.selectedColor = Color.red;
                        buttonColorsFalse.normalColor = Color.red;
                        buttonModal.colors = buttonColorsFalse;
                        tmpTextButton.text = "Coba Lagi";
                        tmpTextButton.color = Color.white;

                        playSoundFromPath.Play("Hanguel/Sounds/wrongSound");
                        chanceToTrySoundQuestion += 1;
                    }

                }
                else
                {
                    simpleBackgroundMusic.StopSound();

                    backgroundModalButton.DOFade(1, .1f);
                    tmpTextButton.text = "■";
                    tmpTextButton.fontSize = 32;
                    tmpTextButton.color = Color.red;
                    ColorBlock buttonColors = buttonModal.colors;
                    buttonColors.selectedColor = Color.white;
                    buttonModal.colors = buttonColors;
                    playSoundFromPath.Play("Hanguel/Sounds/recordSound");
                    isRecordingVoice = true;
                    // voiceQuestionRecognition.OnStartRecord();

                    await voiceRecorderKoreanSpeech.OnRecordButtonClick(keyAnswer: answerSoundHanguel, threshold: 0.8f);

                }




            }
            else if (currentTypeQuiz == CurrentTypeQuiz.image)
            {
                // tmpTextButton.fontSize = 20;


                // ColorBlock buttonColorsLoading = buttonModal.colors;
                // buttonColorsLoading.selectedColor = new Color(0.83137f, 0.4666f, 0.10588f);
                // buttonModal.colors = buttonColorsLoading;
                // buttonModal.interactable = false;
                // tmpTextButton.text = "Loading...";
                // tmpTextButton.color = Color.black;
                // // Color currentColor = drawingQuestionWhiteboardAttachment.color; // Get the current color
                // // currentColor.a = 0f;                       // Set the alpha component to 0
                // // drawingQuestionWhiteboardAttachment.color = currentColor;
                // drawingQuestionWhiteboardAttachmentGameObject.SetActive(false);
                // var (result, errorMessage) = await ocrController.SendDataToServer(answer: answerImageHanguel, threshold: 0.65f);



                // if (result == true)
                // {
                //     buttonModal.interactable = true;
                //     ColorBlock buttonColorsCorrect = buttonModal.colors;
                //     buttonColorsCorrect.normalColor = Color.green;
                //     buttonColorsCorrect.selectedColor = Color.green;
                //     currentCorrectNumber += 1;
                //     indicatorText.text = $"Soal {currentQuestionNumber}/{numberOfQuestion}<br><b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}";
                //     totalCoins += currentQuizCoin;
                //     buttonModal.colors = buttonColorsCorrect;

                //     tmpTextButton.text = "Next";
                //     tmpTextButton.color = Color.white;
                //     playSoundFromPath.Play("Hanguel/Sounds/correctSound");
                //     currentTypeQuiz = CurrentTypeQuiz.none;
                //     finishSelectAnswer = true;
                // }
                // else if (chanceToTryImageQuestion == 2)
                // {
                //     finishSelectAnswer = true;
                //     currentWrongNumber += 1;
                //     indicatorText.text = $"Soal {currentQuestionNumber}/{numberOfQuestion}<br><b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}";

                //     currentTypeQuiz = CurrentTypeQuiz.none;
                //     buttonModal.interactable = true;
                //     tmpTextButton.text = "Next";
                //     tmpTextButton.color = Color.white;
                //     ColorBlock buttonColorsFalse = buttonModal.colors;
                //     buttonColorsFalse.selectedColor = Color.red;
                //     buttonColorsFalse.normalColor = Color.red;
                //     buttonModal.colors = buttonColorsFalse;

                //     // currentColor.a = 1f;                       // Set the alpha component to 0
                //     // drawingQuestionWhiteboardAttachment.color = currentColor;
                //     drawingQuestionWhiteboardAttachmentGameObject.SetActive(false);
                //     // drawingQuestionWhiteboardAttachment.sprite = null;

                //     playSoundFromPath.Play("Hanguel/Sounds/wrongSound");
                //     return;
                // }
                // else
                // {
                //     chanceToTryImageQuestion += 1;
                //     buttonModal.interactable = false;
                //     tmpTextButton.text = "Try Again";
                //     tmpTextButton.color = Color.red;
                //     // currentColor.a = 1f;                       // Set the alpha component to 0
                //     // drawingQuestionWhiteboardAttachment.color = currentColor;
                //     drawingQuestionWhiteboardAttachmentGameObject.SetActive(true);

                //     playSoundFromPath.Play("Hanguel/Sounds/wrongSound");
                // }

                isProcessingImageQuestion = true;
                buttonModal.interactable = false;

                try
                {
                    tmpTextButton.fontSize = 20;

                    ColorBlock buttonColorsLoading = buttonModal.colors;
                    buttonColorsLoading.selectedColor = new Color(0.83137f, 0.4666f, 0.10588f);
                    buttonModal.colors = buttonColorsLoading;

                    tmpTextButton.text = "Loading...";
                    buttonModal.interactable = false;
                    tmpTextButton.color = Color.black;
                    drawingQuestionWhiteboardAttachmentGameObject.SetActive(false);

                    // Add small delay to ensure UI updates are visible
                    await Task.Yield();

                    var (result, errorMessage) = await ocrController.SendDataToServer(answer: answerImageHanguel, threshold: 0.8f);
                    errorOCRMessage.text = errorMessage;

                    if (result == true)
                    {
                        // Success case
                        ColorBlock buttonColorsCorrect = buttonModal.colors;
                        buttonColorsCorrect.normalColor = Color.green;
                        buttonColorsCorrect.selectedColor = Color.green;
                        buttonModal.colors = buttonColorsCorrect;

                        currentCorrectNumber += 1;
                        indicatorText.text = $"Soal {currentQuestionNumber}/{numberOfQuestion}<br><b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}";
                        totalCoins += currentQuizCoin;

                        tmpTextButton.text = "Next";
                        tmpTextButton.color = Color.white;
                        playSoundFromPath.Play("Hanguel/Sounds/correctSound");

                        currentTypeQuiz = CurrentTypeQuiz.none;
                        finishSelectAnswer = true;
                        buttonModal.interactable = true;
                    }
                    else if (chanceToTryImageQuestion == 2)
                    {
                        // Final failure case
                        finishSelectAnswer = true;
                        currentWrongNumber += 1;
                        indicatorText.text = $"Soal {currentQuestionNumber}/{numberOfQuestion}<br><b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}";

                        currentTypeQuiz = CurrentTypeQuiz.none;

                        tmpTextButton.text = "Next";
                        tmpTextButton.color = Color.white;

                        ColorBlock buttonColorsFalse = buttonModal.colors;
                        buttonColorsFalse.selectedColor = Color.red;
                        buttonColorsFalse.normalColor = Color.red;
                        buttonModal.colors = buttonColorsFalse;

                        drawingQuestionWhiteboardAttachmentGameObject.SetActive(false);
                        playSoundFromPath.Play("Hanguel/Sounds/wrongSound");

                        buttonModal.interactable = true;
                    }
                    else
                    {
                        // Try again case
                        chanceToTryImageQuestion += 1;

                        tmpTextButton.text = "Try Again";
                        tmpTextButton.color = Color.red;
                        drawingQuestionWhiteboardAttachmentGameObject.SetActive(true);
                        playSoundFromPath.Play("Hanguel/Sounds/wrongSound");

                        // Re-enable button for try again
                        buttonModal.interactable = false;
                    }
                }
                catch (System.Exception e)
                {
                    // Error handling
                    Debug.LogError($"Image question processing failed: {e.Message}");

                    tmpTextButton.text = "Error - Try Again";
                    tmpTextButton.color = Color.red;
                    buttonModal.interactable = true;

                    // Don't increment chances on error
                    drawingQuestionWhiteboardAttachmentGameObject.SetActive(true);
                }
                finally
                {
                    // Always reset the processing flag
                    isProcessingImageQuestion = false;
                }

            }
            if (currentQuestionNumber == quizManager.quizItems.Count && currentTypeQuiz == CurrentTypeQuiz.none)
            {
                buttonMode = ButtonMode.Finish;

            }
        }





    }

    private void FinishQuiz()
    {
        indicatorText.gameObject.SetActive(false);
        instructionText.gameObject.SetActive(false);
        textQuestion.gameObject.SetActive(false);
        answerGameObject.SetActive(false);
        questionGameObject.SetActive(false);
        imageQuestion.gameObject.SetActive(false);
        textAndSoundAnswer.SetActive(false);
        // drawingQuestion.SetActive(true);
        soundQuestion.SetActive(false);
        float finalScore = currentCorrectNumber * 100 / numberOfQuestion;
        resultText.text = $"<b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}<br><b><size=12>Nilai {finalScore}%</size></b>";
        resultText.gameObject.SetActive(true);
        coinGetting.gameObject.SetActive(true);
        coinText.text = totalCoins.ToString();


        if (finalScore < 70)
        {
            FailInformation.gameObject.SetActive(true);

            buttonModal.interactable = true;
            ColorBlock buttonColorsFalse = buttonModal.colors;
            buttonColorsFalse.selectedColor = Color.red;
            buttonColorsFalse.normalColor = Color.red;
            buttonModal.colors = buttonColorsFalse;
            tmpTextButton.text = "Coba Lagi";
            tmpTextButton.color = Color.white;
            buttonMode = ButtonMode.TryAgainQuiz;
            totalCoins = 0;
        }
        else
        {
            ColorBlock buttonColorsFinish = buttonModal.colors;
            GameManager.Instance.AddScore((int)finalScore);
            buttonColorsFinish.selectedColor = new Color(0.83137f, 0.4666f, 0.10588f);
            buttonColorsFinish.normalColor = new Color(0.83137f, 0.4666f, 0.10588f);
            buttonModal.colors = buttonColorsFinish;
            tmpTextButton.text = "Selesai";
            tmpTextButton.color = Color.white;
            buttonMode = ButtonMode.End;

        }

    }


    private void OnPlayTextButton(string soundPath)
    {
        PlaySoundHanguel.Instance.PlaySoundFromPath(soundPath, audioSource);
    }

    private void OnEndingQuiz()
    {
        Debug.Log("Ending Quiz, time to move (next level data): " + nextLevelData + " nextSceneName: " + nextSceneName);
        GameManager.Instance.UpdateLevel(nextLevelData);
        GameManager.Instance.SwitchSceneToPosition(nextSceneName, "SpawnPoint");
    }


    private void OnEndingLastQuizModul()
    {
        Vector2 endSizeCanvas = new(100, 100); // 100, 100
        Vector2 endPositionTitle = new(0, 0); // 0,0
        Vector2 endPositionCanvas = new(0, -45.3f); // 0, -45.3
        Vector2 endSizeBackground = new(100, 50); // 100, 50
        Vector2 endSizeSubtitle = new(205, 30);
        subtitleTMP.GetComponent<RectTransform>().sizeDelta = endSizeSubtitle;
        modalButtonRect.DOSizeDelta(new Vector2(0, 0), 1f).SetEase(Ease.OutQuint);
        buttonModal.gameObject.SetActive(false);
        tmpTextButton.text = "Mulai";
        canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
        resultText.gameObject.SetActive(false);
        coinGetting.gameObject.SetActive(false);
        backgroundModalButton.gameObject.SetActive(false);
        titleTMP.rectTransform.DOAnchorPos(endPositionTitle, .3f).SetEase(Ease.OutQuint);
        GameManager.Instance.UpdateLevel(nextLevelData);
        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                subtitleTMP.gameObject.SetActive(true);
                textAnimationScript.OnNextAnimation();
                spawnActivatorScript.UnlockAnchors();

            });
    }
}
