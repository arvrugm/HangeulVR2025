
using System.Collections;
using System.Collections.Generic;
using BitWave_Labs.AnimatedTextReveal;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModalRuangVokalSceneAnimation : MonoBehaviour
{
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private RectTransform titleRect;
    [SerializeField] private RectTransform subtitleRect;
    [SerializeField] private TextMeshProUGUI tmpTextButton;
    [SerializeField] private GameObject modalButton;
    [SerializeField] private Image backgroundModalButton;
    // [SerializeField] private List<Image> backgroundPlayButtons;
    [SerializeField] private GameObject gameObjectsPlayButtons;

    [SerializeField] private GameObject textAnimationObject;
    [SerializeField] private TextMeshProUGUI hangulCharacters;
    [SerializeField] private HangulDrawerWithGuidence hangulDrawerWithGuidenceClass;
    private List<List<Stroke>> listListStrokes = new List<List<Stroke>>()
{
    // This Word ㅏ
    new List<Stroke>()
    {
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 1.3f, 3.2f), new Vector3(0, 0.5f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 1f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 0.9f, 3.2f), new Vector3(0.12f, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }
    },

    //This word ㅓ
    new List<Stroke>()
    {
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 1.3f, 3.2f), new Vector3(0, 0.5f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 1f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.12f, 0.9f, 3.2f), new Vector3(0, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }
    },

    //This word ㅗ
    new List<Stroke>()
    {
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 1.3f, 3.2f), new Vector3(0, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 1f,
            isCircle = false
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.4f, 0.9f, 3.2f), new Vector3(0.4f, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }
    },

    //This word ㅜ
    new List<Stroke>()
    {
        new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.4f, 0.9f, 3.2f), new Vector3(0.4f, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        },
        new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 0.9f, 3.2f), new Vector3(0, 0.5f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        }
    },
    // This word ㅡ
    new List<Stroke>()
    {
       new Stroke()
        {
            points = new Vector3[] { new Vector3(-0.4f, 0.9f, 3.2f), new Vector3(0.4f, 0.9f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 0f,
            isCircle = false,
        },
    },

    // This word ㅣ
    new List<Stroke>()
    {
         new Stroke()
        {
            points = new Vector3[] { new Vector3(0, 1.3f, 3.2f), new Vector3(0, 0.5f, 3.2f) },
            drawDuration = 1f,
            drawDelay = 1f,
            isCircle = false
        },
    }
};


    private AnimateText textAnimationScript;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnPlayCharacter(int index)
    {
        hangulDrawerWithGuidenceClass.PlayHanguel(listListStrokes[index]);
    }


    public void OnStartCourse()
    {
        Vector2 endSizeCanvas = new(300, 150); // 150, 100
        Vector2 endPositionCanvas = new(0, 56); // 0, 2
        Vector2 endPositionTitle = new(0, 25); // 0,0
        Vector2 endPositionSubtitle = new(0, 26); // 5,0
        Vector2 endSizeSubtitle = new(295, 50); // 170, 50
        Vector2 endPositionButton = new(98.4f, -35); // 51.4f, -35 
        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            canvasRect.DOAnchorPos(endPositionCanvas, 2f).SetEase(Ease.OutQuint);
            titleRect.DOAnchorPos(endPositionTitle, 2f).SetEase(Ease.OutQuint);
            subtitleRect.DOAnchorPos(endPositionSubtitle, 2f).SetEase(Ease.OutQuint);
            subtitleRect.sizeDelta = endSizeSubtitle;
            textAnimationScript = textAnimationObject.GetComponent<AnimateText>();
            textAnimationScript.OnNextAnimation();
            hangulCharacters.gameObject.SetActive(true);
            hangulCharacters.alpha = 0f;
            hangulCharacters.DOFade(1.5f, 1f).SetEase(Ease.InQuint);

            gameObjectsPlayButtons.SetActive(true);
        });

        Color targetColor = tmpTextButton.color;
        backgroundModalButton.DOFade(0, 1f).SetEase(Ease.OutQuint);
        tmpTextButton.DOColor(new Color(targetColor.r, targetColor.g, targetColor.b, 0f), 1f)
            .OnComplete(() =>
            {
                modalButton.SetActive(false);
            });
    }




}
