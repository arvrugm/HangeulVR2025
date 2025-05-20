using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BitWave_Labs.AnimatedTextReveal;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public enum ButtonMode
{
    Initial,  // Value = 0 (default)
    StartQuiz,   // Value = 1
    DoingQuiz,  // Value = 2
    Finish    // Value = 3
}
public class Quiz1ModalScript : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private RectTransform canvasRect;


    [SerializeField] private RectTransform modalButton;
    private QuizManager quizManager;

    [SerializeField] private RectTransform backgroundModalButtonRect;



    [SerializeField] private TextMeshProUGUI titleTMP;
    [SerializeField] private TextMeshProUGUI textQuestion;



    [SerializeField] private Image backgroundModalButton;
    [SerializeField] private TextMeshProUGUI tmpTextButton;
    [SerializeField] private GameObject textAnimationObject;
    [SerializeField] private TextMeshProUGUI subtitleTMP;
    [SerializeField] private ButtonOptionsGenerator buttonGenerator;

    private ButtonMode buttonMode = ButtonMode.Initial;

    public void ShowQuestion(string question, string[] options, string[] soundOptions, int correctAnswerIndex)
    {
        Debug.Log($"Answer Options: {options.Count()}");

        Debug.Log($"Sound Options: {soundOptions.Count()}");
        textQuestion.text = question;
        textQuestion.gameObject.SetActive(true);

        // Generate option buttons
        buttonGenerator.GenerateOptionButtons(options, soundOptions, fontSizeParams: 20f, onOptionSelected: (selectedIndex) =>
        {
            bool isCorrect = (selectedIndex == correctAnswerIndex);
            HandleAnswer(isCorrect);
        });
    }

    private void HandleAnswer(bool isCorrect)
    {
        // Handle correct/incorrect answer
        if (isCorrect)
        {
            // Correct answer logic
        }
        else
        {
            // Incorrect answer logic
        }
    }
    private AnimateText textAnimationScript;

    void Start()
    {
        quizManager = gameObject.AddComponent<QuizManager>();
    }

    // Update is called once per frame
    void Update()
    {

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
                    modalButton.gameObject.SetActive(false);
                    tmpTextButton.text = "Mulai";
                    backgroundModalButtonRect.anchoredPosition = new Vector3(0, -20, 0);
                    tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 1f), 1f);
                    modalButton.DOSizeDelta(new Vector2(100, 50), 1f).SetEase(Ease.OutQuint);
                    modalButton.gameObject.SetActive(true);
                    buttonMode = ButtonMode.StartQuiz;


                });
        }
        else if (buttonMode == ButtonMode.StartQuiz)
        {
            StartQuiz();

        }
        else if (buttonMode == ButtonMode.DoingQuiz)
        {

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

        modalButton.DOSizeDelta(new Vector2(0, 0), 1f).SetEase(Ease.OutQuint);
        modalButton.gameObject.SetActive(false);
        subtitleTMP.gameObject.SetActive(false);
        canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
            {

                titleTMP.rectTransform.DOAnchorPos(endPositionTitle, .3f).SetEase(Ease.OutQuint);
                modalButton.gameObject.SetActive(false);
                backgroundModalButtonRect.anchoredPosition = endPositionButton;
                tmpTextButton.text = "Cek";
                modalButton.DOSizeDelta(endSizeButton, 1f).SetEase(Ease.OutQuint);
                backgroundModalButton.rectTransform.DOSizeDelta(endSizeBackground, .5f).SetEase(Ease.OutQuint);

                modalButton.gameObject.SetActive(true);
                DoingQuiz();

            });
        buttonMode = ButtonMode.DoingQuiz;
    }


    private void DoingQuiz()
    {


        List<QuizItem> quizItems = quizManager.quizItems;

        for (int i = 0; i < quizItems.Count; i++)
        {
            if (quizItems[i] is TextMultipleChoiceQuiz)
            {
                TextMultipleChoiceQuiz multipleChoiceQuiz = quizItems[i] as TextMultipleChoiceQuiz;
                ShowQuestion(multipleChoiceQuiz.questionText, multipleChoiceQuiz.answerOptions, multipleChoiceQuiz.answerSounds, 1);
            }
        }
    }
}
