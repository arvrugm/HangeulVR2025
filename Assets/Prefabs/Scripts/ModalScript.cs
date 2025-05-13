using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class ModalScript : MonoBehaviour
{
    // Start is called before the first frame update
    private RectTransform modalRect;
    private Vector2 originalSize;
    public float animationDuration = 0.5f;

    void Awake()
    {
        modalRect = GetComponent<RectTransform>();
        originalSize = modalRect.sizeDelta;

        // Start with zero size
        modalRect.sizeDelta = Vector2.zero;
    }

    void OnEnable()
    {
        // Animate from zero to original size when enabled
        // AnimateIn();
        // AnimateOut();
    }

    public void AnimateIn()
    {
        // Make sure modal is visible but at zero scale
        gameObject.SetActive(true);

        // Animate to normal scale (1,1,1) with a bounce effect
        modalRect.DOScale(Vector3.one, animationDuration)
            .SetEase(Ease.OutBack);
    }

    public void AnimateOut()
    {
        // Animate back to zero scale and deactivate
        modalRect.DOScale(Vector3.zero, animationDuration)
            .SetEase(Ease.InBack)
            .OnComplete(() => gameObject.SetActive(false));
    }
}
