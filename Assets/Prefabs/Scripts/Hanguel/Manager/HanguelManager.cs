using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class HanguelManager : MonoBehaviour
{// Simple parsing using JsonUtility - just like your example


    public List<HangulData> listHangulData = new List<HangulData>();

    private const string DEFAULT_BASE_PATH = "Hanguel/Data/";
    public void LoadHangulData(string jsonFileName)
    {
        listHangulData.Clear();
        try
        {
            string fullPath = Path.Combine(DEFAULT_BASE_PATH, jsonFileName);

            // Load JSON file from Resources folder
            TextAsset jsonTextAsset = Resources.Load<TextAsset>(fullPath);

            if (jsonTextAsset == null)
            {
                Debug.LogError($"Failed to load {jsonFileName}.json from Resources/{DEFAULT_BASE_PATH}");
                return;
            }

            string jsonContent = jsonTextAsset.text;
            // Parse using JsonUtility - exactly like your code
            HangulCharactersRoot quizData = JsonUtility.FromJson<HangulCharactersRoot>(jsonContent);

            // Convert to your data structures
            foreach (HangulDataJson hangulJson in quizData.characters)
            {
                HangulData hangulData = hangulJson.ToHangulData();

                listHangulData.Add(hangulData);
            }

            Debug.Log($"Successfully loaded {quizData.characters.Length} characters");
        }
        catch (Exception e)
        {
            Debug.LogError($"Error parsing JSON: {e.Message}");
        }
    }


}