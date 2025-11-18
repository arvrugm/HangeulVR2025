using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.MixedReality.Toolkit.Experimental.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InputKeyboardScript : MonoBehaviour
{
    private TMP_InputField inputField;

    public Action<string> OnOkeSetName;

    void Start()
    {
        inputField = GetComponent<TMP_InputField>();
        inputField.onSelect.AddListener(x =>
        {
            OpenKeyboard();
        });

    }


    private void OpenKeyboard()
    {

        NonNativeKeyboard.Instance.PresentKeyboard(inputField.text);
    }

    public void OnClickOK()
    {
        OnOkeSetName.Invoke(inputField.text);
    }


    public void ClocseKeyboard()
    {
        NonNativeKeyboard.Instance.Close();
    }

    public void ClearText()
    {
        inputField.text = "";
    }

    public void DeleteText()
    {
        string text = inputField.text.Remove(inputField.text.Length - 1);
        inputField.text = text;
    }



}
