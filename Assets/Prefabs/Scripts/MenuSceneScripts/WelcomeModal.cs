using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class WelcomeModal : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private TextMeshProUGUI halo;
    [SerializeField] private MenuModalScript menuModalScript;

    private CanvasGroup welcomeModalCanvasGroup;
    private RectTransform welcomeModalRectTransform;

    private Ease defaultTween = Ease.OutQuint;

    void Awake()
    {
        welcomeModalCanvasGroup = gameObject.GetComponent<CanvasGroup>();
        welcomeModalRectTransform = gameObject.GetComponent<RectTransform>();

    }

    void Start()
    {
        LeftControllerModalSesi2Script.Instance.DebugAction = (text) =>
                {
                    halo.text = text;
                };

    }



    public void OkButtonModal()
    {
        welcomeModalRectTransform.DOAnchorPos3D(new(3, -0.396f, 1.113f), 3f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
        welcomeModalCanvasGroup.DOFade(0, 1f).SetEase(defaultTween);
        menuModalScript.OnOKWelcomeModalPressed();
    }





}
