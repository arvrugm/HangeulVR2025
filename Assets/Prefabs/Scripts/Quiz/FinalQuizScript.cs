using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BitWave_Labs.AnimatedTextReveal;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using URandom = UnityEngine.Random;
public class FinalQuizScript : MonoBehaviour
{
    [SerializeField] private SimpleBackgroundMusic simpleBackgroundMusic;

    [SerializeField] private RectTransform canvasRect;


    private RectTransform modalButtonRect;
    private QuizManager quizManager;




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
    [SerializeField] private Image imageQuestion;
    private Button imageQuestionButton;



    private Button buttonPlaySoundQuestion;
    private Image imageSoundQuestion;
    private TextMeshProUGUI hangulWordSoundQuestion;





    [SerializeField] private AudioSource audioSource;

    [SerializeField] private Button buttonModal;

    [SerializeField] private Image backgroundModalButton;
    private TextMeshProUGUI tmpTextButton;
    [SerializeField] private GameObject textAnimationObject;
    [SerializeField] private TextMeshProUGUI subtitleTMP;

    [SerializeField] private GameObject textAndSoundAnswer;

    List<string> quizDataName = new List<string>
        {
            "finalQuiz1",
            "finalQuiz2",
            "finalQuiz3"
        };

    private bool isRecordingVoice = false;

    private ButtonOptionsGenerator buttonGenerator;

    private string answerSoundHanguel = "";


    private VoiceRecorderKoreanSpeech voiceRecorderKoreanSpeech;

    private ButtonMode buttonMode = ButtonMode.Initial;
    private bool isProcessingImageQuestion = false;

    private int chanceToTrySoundQuestion = 0;
    private int currentQuestionNumber = 0;
    private int currentCorrectNumber = 0;
    private int currentWrongNumber = 0;

    private int numberOfQuestion = 0;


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
        buttonGenerator.GenerateOptionButtons(answerGameObject: answerGameObject, optionTexts: options, buttonSizeParams: new Vector2(43, 30), soundOptionTexts: soundOptions, spacingParams: 15, fontSizeParams: 10f, fontFamily: "Fonts/NotoSansKR-Regular SDF", onOptionSelected: (selectedIndex) =>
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
        SetUpImageQuestionButton();
    }

    void Start()
    {



    }

    // Update is called once per frame
    void Update()
    {

    }

    private void SetUpImageQuestionButton()
    {
        imageQuestionButton = imageQuestion.transform.GetChild(0).GetComponent<Button>();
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

        imageSoundQuestion = soundQuestion.transform.GetChild(2).GetComponent<Image>();
        buttonPlaySoundQuestion = soundQuestion.GetComponentInChildren<Button>();
        hangulWordSoundQuestion = soundQuestion.transform.Find("KoreanWord")?.GetComponent<TextMeshProUGUI>();
        GameObject voiceRecognitionGameObject = GameObject.Find("VoiceRecognition");
        voiceRecorderKoreanSpeech = voiceRecognitionGameObject.GetComponent<VoiceRecorderKoreanSpeech>();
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
            string quizData = GetRandomString(quizDataName);
            Debug.Log("Random Data: " + quizData);
            quizManager.OnGetDataQuiz(quizData, isSuffleGame: false);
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
        else
        {
            FinishQuiz();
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




                textAndSoundAnswer.SetActive(true);
                drawingQuestion.SetActive(false);
                soundQuestion.SetActive(false);
                currentTypeQuiz = CurrentTypeQuiz.multipleChoice;
                TextMultipleChoiceQuiz multipleChoiceQuiz = quizItems[currentIndexQuiz] as TextMultipleChoiceQuiz;
                if (quizItems[currentIndexQuiz].id.Contains("image"))
                {
                    isImageQuestionType = true;
                    imageQuestion.gameObject.SetActive(true);
                    imageQuestionButton.gameObject.SetActive(true);
                    imageQuestionButton.onClick.AddListener(() =>
                    {
                        OnPlayTextButton(multipleChoiceQuiz.questionSound);

                    });
                }
                else
                {
                    textQuestion.gameObject.SetActive(true);
                }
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
                imageQuestionButton.gameObject.SetActive(false);
                imageQuestionButton.onClick.RemoveAllListeners();
                textButtonPlay.gameObject.SetActive(false);
                textButtonPlay.onClick.RemoveAllListeners();
                buttonPlaySoundQuestion.gameObject.SetActive(false);

                textAndSoundAnswer.SetActive(false);
                drawingQuestion.SetActive(false);
                soundQuestion.SetActive(true);
                currentTypeQuiz = CurrentTypeQuiz.sound;
                SoundVoiceQuiz soundQuestionData = quizItems[currentIndexQuiz] as SoundVoiceQuiz;
                if (soundQuestionData.id.Contains("image"))
                {
                    hangulWordSoundQuestion.gameObject.SetActive(false);
                    // buttonPlaySoundQuestion.transform.localPosition = new Vector3(-37, -5, 0);
                    if (!imageQuestion.IsActive())
                    {
                        imageSoundQuestion.gameObject.SetActive(true);
                    }
                    imageSoundQuestion.sprite = Resources.Load<Sprite>(soundQuestionData.imagePath);


                }
                else
                {
                    imageSoundQuestion.gameObject.SetActive(false);

                    buttonPlaySoundQuestion.transform.localPosition = new Vector3(-37, 5, 0);

                    hangulWordSoundQuestion.gameObject.SetActive(true);

                    hangulWordSoundQuestion.text = soundQuestionData.expectedVoiceResponse;
                }
                // buttonPlaySoundQuestion.onClick.AddListener(() =>
                // {
                //     playSoundFromPath.Play(soundQuestionData.audioClipPath);
                // });

                currentQuizCoin = soundQuestionData.scoreValue;

                answerSoundHanguel = soundQuestionData.expectedVoiceResponse;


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
            if (currentQuestionNumber == quizManager.quizItems.Count && currentTypeQuiz == CurrentTypeQuiz.none)
            {
                buttonMode = ButtonMode.Finish;
                errorOCRMessage.text = "ButtonMode.Finish";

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
        drawingQuestion.SetActive(true);
        soundQuestion.SetActive(false);
        float finalScore = currentCorrectNumber * 100 / numberOfQuestion;
        resultText.text = $"<b><color=blue>Benar</color></b>: {currentCorrectNumber}<br><b><color=red>Salah</color></b>: {currentWrongNumber}<br><b><size=12>Nilai {finalScore}%</size></b>";
        resultText.gameObject.SetActive(true);
        coinGetting.gameObject.SetActive(true);
        coinText.text = totalCoins.ToString();


        if (finalScore < 100)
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
            buttonColorsFinish.selectedColor = new Color(0.83137f, 0.4666f, 0.10588f);
            buttonColorsFinish.normalColor = new Color(0.83137f, 0.4666f, 0.10588f);
            buttonModal.colors = buttonColorsFinish;
            tmpTextButton.text = "Selesai";
            tmpTextButton.color = Color.white;
        }

    }


    private void OnPlayTextButton(string soundPath)
    {
        PlaySoundHanguel.Instance.PlaySoundFromPath(soundPath, audioSource);
    }

    public string GetRandomString(List<string> stringList)
    {
        if (stringList == null || stringList.Count == 0)
            return string.Empty;

        int randomIndex = URandom.Range(0, stringList.Count);
        return stringList[randomIndex];
    }
}
