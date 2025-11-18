using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class ConfigurationItem : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private CanvasGroup infoModalCanvasGroup;
    [SerializeField] private RectTransform infoModalRect;
    bool isFinishAnimation = true;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ShowModalKonfiguration()
    {
        if (isFinishAnimation)
        {
            infoModalCanvasGroup.alpha = 0;
            infoModalRect.localScale = Vector3.zero;
            infoModalCanvasGroup.gameObject.SetActive(true);
            infoModalCanvasGroup.DOFade(1, 1).SetEase(Ease.OutQuint);
            infoModalRect.DOScale(new Vector3(0.01952205f, 0.01952205f, 0.01952205f), 1f).SetEase(Ease.OutQuint);
        }

    }

    public void HideModalKonfiguration()
    {
        isFinishAnimation = false;

        infoModalCanvasGroup.DOFade(0, 1).SetEase(Ease.OutQuint);
        infoModalRect.DOScale(Vector3.zero, 1).SetEase(Ease.OutQuint).OnComplete(() =>
        {
            infoModalCanvasGroup.gameObject.SetActive(false);
            isFinishAnimation = true;
        });
    }
}
