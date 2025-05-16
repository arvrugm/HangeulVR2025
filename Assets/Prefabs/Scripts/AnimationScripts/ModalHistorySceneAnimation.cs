using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class ModalHistorySceneAnimation : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private RectTransform titleRect;
    [SerializeField] private RectTransform subtitleRect;
    [SerializeField] private RectTransform buttonRect;
    [SerializeField] private Image SejongKingImage;




    [SerializeField] private float durationCanvas = 1f;
    [SerializeField] private Ease easeType = Ease.OutBack;
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    public void StartTheAnimationSejongKing()
    {
        OnStartAnimationSejongKing();
    }

    private void OnStartAnimationSejongKing()
    {
        Vector2 endSizeCanvas = new(250, 100); // 150, 100
        Vector2 endPositionTitle = new(-50, 0); // 0,0
        Vector2 endPositionSubtitle = new(-20, 4.7f); // 21.9f, 4.7f
        Vector2 endPositionButton = new(98.4f, -35); // 51.4f, -35 
        Vector2 endPositionSejongKingImage = new(50, 0); // 0,0


        // Animate to end size
        canvasRect.DOSizeDelta(endSizeCanvas, 1f).SetEase(easeType);
        titleRect.DOAnchorPos(endPositionTitle, 3f).SetEase(Ease.OutQuint);
        subtitleRect.DOAnchorPos(endPositionSubtitle, 1.5f)
        .SetEase(Ease.OutQuint).OnComplete(() =>
        {
            SejongKingImage.DOFade(1f, 1.5f).SetEase(Ease.OutQuint);
        });
        buttonRect.DOAnchorPos(endPositionButton, 3f).SetEase(Ease.OutQuint);
        SejongKingImage.rectTransform.DOAnchorPos(endPositionSejongKingImage, 3f).SetEase(Ease.OutQuint);
        // SejongKingImage.DOFade(1f, 10f).SetEase(Ease.OutQuint);



    }
}
