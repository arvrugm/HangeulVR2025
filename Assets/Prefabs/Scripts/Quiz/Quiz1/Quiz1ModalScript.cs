using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BitWave_Labs.AnimatedTextReveal;
using DG.Tweening;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class Quiz1ModalScript : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private RectTransform canvasRect;


    private RectTransform modalButtonRect;
    private QuizManager quizManager;

    private OCRController ocrController;

    [SerializeField] private Camera screenshotCamera;

    // Quiz Main Controller Variables
    private CurrentTypeQuiz currentTypeQuiz = CurrentTypeQuiz.none;
    private int currentIndexQuiz = 0;
    private string currentQuizAnswer = "";
    private int? selectedIndexButtonOption = null;

    private PlaySoundFromPath playSoundFromPath;
    private bool finishSelectAnswer = false;


    [SerializeField] private RectTransform backgroundModalButtonRect;



    [SerializeField] private TextMeshProUGUI titleTMP;
    [SerializeField] private TextMeshProUGUI textQuestion;
    [SerializeField] private GameObject soundQuestion;
    [SerializeField] private GameObject imageQuestion;

    [SerializeField] private GameObject imageQuestionWhiteboardAttachmentGameObject;



    private Button buttonPlaySoundQuestion;
    private TextMeshProUGUI hangulWordSoundQuestion;

    private TextMeshProUGUI hangulWordImageQuestion;



    [SerializeField] private AudioSource audioSource;

    [SerializeField] private Button buttonModal;

    [SerializeField] private Image backgroundModalButton;
    private TextMeshProUGUI tmpTextButton;
    [SerializeField] private GameObject textAnimationObject;
    [SerializeField] private TextMeshProUGUI subtitleTMP;

    [SerializeField] private GameObject textAndSoundAnswer;

    private bool isRecordingVoice = false;

    private ButtonOptionsGenerator buttonGenerator;

    private string answerSoundHanguel = "";
    private string answerImageHanguel = "";

    private VoiceQuestionRecognition voiceQuestionRecognition;

    private Image imageQuestionWhiteboardAttachment;

    private ButtonMode buttonMode = ButtonMode.Initial;


    public void ShowQuestionMultipleChoice(string question, string[] options, string[] soundOptions)
    {
        textQuestion.text = question;

        // Generate option buttons
        buttonGenerator.GenerateOptionButtons(optionTexts: options, soundOptionTexts: soundOptions, fontSizeParams: 20f, onOptionSelected: (selectedIndex) =>
        {

            selectedIndexButtonOption = selectedIndex;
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
        SetUpImageQuestion();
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
        GameObject voiceControllerGameObject = GameObject.Find("VoiceController");
        voiceQuestionRecognition = voiceControllerGameObject.GetComponent<VoiceQuestionRecognition>();
    }

    private void SetUpMultipleChoiceQuestion()
    {
        buttonGenerator = textAndSoundAnswer.GetComponent<ButtonOptionsGenerator>();
    }

    private void SetUpSoundQuestion()
    {
        if (soundQuestion == null) return;

        buttonPlaySoundQuestion = soundQuestion.GetComponentInChildren<Button>();
        hangulWordSoundQuestion = soundQuestion.transform.Find("KoreanWord")?.GetComponent<TextMeshProUGUI>();
    }

    private void SetUpImageQuestion()
    {
        ocrController = gameObject.AddComponent<OCRController>();
        ocrController.screenshotCamera = screenshotCamera;
        hangulWordImageQuestion = imageQuestion.transform.Find("KoreanWord")?.GetComponent<TextMeshProUGUI>();
        imageQuestionWhiteboardAttachment = imageQuestionWhiteboardAttachmentGameObject.transform.Find("Image")?.GetComponent<Image>();
    }

    private void SetUpSoundPlayerManager()
    {
        playSoundFromPath = gameObject.AddComponent<PlaySoundFromPath>();
        playSoundFromPath.audioSource = audioSource;
    }


    public void OnButtonTapped()
    {
        if (buttonMode == ButtonMode.Initial)
        {
            quizManager.OnGetDataQuiz("quizzes");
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
                NextQuiz();
            }
            else
            {
                CheckAnswer();
            }
        }
        else
        {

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

            });
        buttonMode = ButtonMode.DoingQuiz;
    }


    private void NextQuiz()
    {


        List<QuizItem> quizItems = quizManager.quizItems;

        if (currentIndexQuiz < quizItems.Count)
        {
            if (quizItems[currentIndexQuiz] is TextMultipleChoiceQuiz)
            {
                buttonModal.interactable = false;
                ColorBlock buttonColors = buttonModal.colors;
                buttonColors.selectedColor = new Color(0.83137f, 0.4666f, 0.10588f);
                buttonModal.colors = buttonColors;
                tmpTextButton.text = "Cek";
                finishSelectAnswer = false;
                textQuestion.gameObject.SetActive(true);
                textAndSoundAnswer.SetActive(true);
                imageQuestion.SetActive(false);
                soundQuestion.SetActive(false);
                currentTypeQuiz = CurrentTypeQuiz.multipleChoice;
                TextMultipleChoiceQuiz multipleChoiceQuiz = quizItems[currentIndexQuiz] as TextMultipleChoiceQuiz;
                currentQuizAnswer = multipleChoiceQuiz.correctAnswerIndex.ToString();
                ShowQuestionMultipleChoice(multipleChoiceQuiz.questionText, multipleChoiceQuiz.answerOptions, multipleChoiceQuiz.answerSounds);
            }
            else if (quizItems[currentIndexQuiz] is SoundVoiceQuiz)
            {


                buttonModal.interactable = true;
                ColorBlock buttonColors = buttonModal.colors;
                buttonColors.selectedColor = new Color(0.83137f, 0.4666f, 0.10588f);
                buttonModal.colors = buttonColors;
                tmpTextButton.text = "Record";
                finishSelectAnswer = false;
                textQuestion.gameObject.SetActive(false);
                textAndSoundAnswer.SetActive(false);
                imageQuestion.SetActive(false);
                soundQuestion.SetActive(true);
                currentTypeQuiz = CurrentTypeQuiz.sound;
                SoundVoiceQuiz soundQuestionData = quizItems[currentIndexQuiz] as SoundVoiceQuiz;
                hangulWordSoundQuestion.text = soundQuestionData.expectedVoiceResponse;
                buttonPlaySoundQuestion.onClick.AddListener(() =>
                {
                    playSoundFromPath.Play(soundQuestionData.audioClipPath);
                });
                answerSoundHanguel = soundQuestionData.expectedVoiceResponse;


            }
            else
            {
                buttonModal.interactable = false;
                tmpTextButton.text = "...";
                finishSelectAnswer = false;
                textQuestion.gameObject.SetActive(false);
                textAndSoundAnswer.SetActive(false);
                imageQuestion.SetActive(true);
                soundQuestion.SetActive(false);
                currentTypeQuiz = CurrentTypeQuiz.image;
                ImageDrawingQuiz imageDrawingQuizData = quizItems[currentIndexQuiz] as ImageDrawingQuiz;
                hangulWordImageQuestion.text = imageDrawingQuizData.expectedCharacter;
                hangulWordImageQuestion.fontSize = 27;
                Color currentColor = imageQuestionWhiteboardAttachment.color; // Get the current color
                currentColor.a = 0f;                       // Set the alpha component to 0
                imageQuestionWhiteboardAttachment.color = currentColor;
                imageQuestionWhiteboardAttachment.sprite = Resources.Load<Sprite>(imageDrawingQuizData.imagePath);
                imageQuestionWhiteboardAttachment.rectTransform.sizeDelta = new Vector2(imageDrawingQuizData.imageRelativeWidth, imageDrawingQuizData.imageRelativeHeight);
                currentColor.a = 1f;                       // Set the alpha component to 0
                imageQuestionWhiteboardAttachment.color = currentColor;
                answerImageHanguel = imageDrawingQuizData.expectedCharacter;
            }



            currentIndexQuiz += 1;

        }




    }

    private async void CheckAnswer()
    {
        if (currentTypeQuiz == CurrentTypeQuiz.multipleChoice)
        {
            if (selectedIndexButtonOption != null && selectedIndexButtonOption.ToString() == currentQuizAnswer)
            {
                ColorBlock colors = buttonGenerator.buttons[selectedIndexButtonOption ?? 0].colors;
                colors.normalColor = Color.green;
                colors.disabledColor = Color.green;
                buttonGenerator.buttons[selectedIndexButtonOption ?? 0].colors = colors;
                playSoundFromPath.Play("Hanguel/Sounds/correctSound");
                foreach (Button button in buttonGenerator.buttons)
                {
                    button.interactable = false;
                }
                ColorBlock buttonColors = buttonModal.colors;
                buttonColors.selectedColor = Color.green;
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
                foreach (Button button in buttonGenerator.buttons)
                {
                    button.interactable = false;
                }

                ColorBlock buttonColors = buttonModal.colors;
                buttonColors.selectedColor = Color.red;
                buttonModal.colors = buttonColors;
                tmpTextButton.text = "Next";
                finishSelectAnswer = true;




            }
        }
        else if (currentTypeQuiz == CurrentTypeQuiz.sound)
        {
            if (isRecordingVoice)
            {
                backgroundModalButton.DOFade(0, .1f);
                tmpTextButton.fontSize = 20;
                ColorBlock buttonColorsLoading = buttonModal.colors;
                buttonColorsLoading.selectedColor = new Color(0.83137f, 0.4666f, 0.10588f);
                buttonModal.colors = buttonColorsLoading;
                tmpTextButton.text = "Loading...";
                tmpTextButton.color = Color.white;
                isRecordingVoice = false;



                bool isCorrectResult = await voiceQuestionRecognition.OnStopRecord(keyAnswer: answerSoundHanguel, similarityThreshold: 0.8f);

                if (isCorrectResult)
                {
                    tmpTextButton.fontSize = 20;
                    ColorBlock buttonColorsCorrect = buttonModal.colors;
                    buttonColorsCorrect.selectedColor = Color.green;
                    buttonModal.colors = buttonColorsCorrect;
                    tmpTextButton.text = "Next";
                    tmpTextButton.color = Color.white;

                    playSoundFromPath.Play("Hanguel/Sounds/correctSound");
                    finishSelectAnswer = true;
                }
                else
                {
                    tmpTextButton.fontSize = 20;
                    ColorBlock buttonColorsFalse = buttonModal.colors;
                    buttonColorsFalse.selectedColor = Color.red;
                    buttonModal.colors = buttonColorsFalse;
                    tmpTextButton.text = "Coba Lagi";
                    tmpTextButton.color = Color.white;

                    playSoundFromPath.Play("Hanguel/Sounds/wrongSound");
                }

            }
            else
            {
                backgroundModalButton.DOFade(1, .1f);
                tmpTextButton.text = "■";
                tmpTextButton.fontSize = 32;
                tmpTextButton.color = Color.red;
                ColorBlock buttonColors = buttonModal.colors;
                buttonColors.selectedColor = Color.white;
                buttonModal.colors = buttonColors;
                playSoundFromPath.Play("Hanguel/Sounds/recordSound");
                isRecordingVoice = true;
                voiceQuestionRecognition.OnStartRecord();
            }

        }
        else if (currentTypeQuiz == CurrentTypeQuiz.image)
        {
            tmpTextButton.fontSize = 20;
            buttonModal.interactable = true;

            ColorBlock buttonColorsLoading = buttonModal.colors;
            buttonColorsLoading.selectedColor = new Color(0.83137f, 0.4666f, 0.10588f);
            buttonModal.colors = buttonColorsLoading;
            tmpTextButton.text = "Loading...";
            tmpTextButton.color = Color.white;
            Color currentColor = imageQuestionWhiteboardAttachment.color; // Get the current color
            currentColor.a = 0f;                       // Set the alpha component to 0
            imageQuestionWhiteboardAttachment.color = currentColor;
            bool result = await ocrController.SendDataToServer(answer: answerImageHanguel, threshold: 0.8f);

            if (result == true)
            {
                buttonModal.interactable = true;
                ColorBlock buttonColorsCorrect = buttonModal.colors;
                buttonColorsCorrect.normalColor = Color.green;
                buttonColorsCorrect.selectedColor = Color.green;
                buttonModal.colors = buttonColorsCorrect;
                tmpTextButton.text = "Next";
                tmpTextButton.color = Color.white;
                playSoundFromPath.Play("Hanguel/Sounds/correctSound");

                finishSelectAnswer = true;
            }
            else
            {
                buttonModal.interactable = false;
                tmpTextButton.text = "Try Again";
                currentColor.a = 1f;                       // Set the alpha component to 0
                imageQuestionWhiteboardAttachment.color = currentColor;
                playSoundFromPath.Play("Hanguel/Sounds/wrongSound");
            }

        }
        else
        {

        }
    }
}
