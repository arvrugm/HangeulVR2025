using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class SizeAnimation : MonoBehaviour
{
    [SerializeField] private RectTransform canvasRect;
    [SerializeField] private Vector2 endSize = new Vector2(300, 100);
    [SerializeField] private float duration = 1f;
    [SerializeField] private Ease easeType = Ease.OutBack;
    // Start is called before the first frame update
    void Start()
    {
        if (canvasRect == null)
        {
            canvasRect = GetComponent<RectTransform>();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnStartAnimation()
    {

        // Animate to end size
        canvasRect.DOSizeDelta(endSize, duration)
            .SetEase(easeType)
            .OnComplete(() =>
            {
                Debug.Log("Resize animation completed!");
            });
    }
}
