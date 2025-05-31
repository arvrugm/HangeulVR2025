using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonPointerListener : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    private TextMeshProUGUI buttonText;

    void Awake()
    {
        buttonText = gameObject.GetComponentInChildren<TextMeshProUGUI>();
    }

    void OnEnable()
    {
        // Reset to normal color when button is shown
        if (buttonText != null)
            buttonText.color = Color.black;
    }



    public void OnPointerExit(PointerEventData eventData)
    {
        buttonText.color = Color.black;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        buttonText.color = Color.white;

    }
}
