using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
public enum ButtonMode
{
    Initial,  // Value = 0 (default)
    StartQuiz,
    TryAgainQuiz,   // Value = 1
    DoingQuiz,  // Value = 2
    Finish,
    End
    // Value = 3
}

public enum CurrentTypeQuiz
{
    multipleChoice,
    sound,
    image,

    none
}
public class QuizManager : MonoBehaviour
{

    // Combined list for all quiz items
    public List<QuizItem> quizItems = new List<QuizItem>();
    private const string DEFAULT_BASE_PATH = "Hanguel/Data/";
    public void OnGetDataQuiz(string jsonFileName, bool isSuffleGame = true)
    {
        LoadQuizzesFromJson(jsonFileName);
        if (isSuffleGame)
        {
            ShuffleQuizzes();

        }
    }

    // Load quizzes from JSON file
    public void LoadQuizzesFromJson(string jsonFileName)
    {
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

            // Parse JSON
            QuizData quizData = JsonUtility.FromJson<QuizData>(jsonContent);

            // Clear existing list
            quizItems.Clear();

            // Add all quizzes to the combined list
            if (quizData.textQuizzes != null)
            {
                quizItems.AddRange(quizData.textQuizzes);
            }

            if (quizData.soundQuizzes != null)
            {
                quizItems.AddRange(quizData.soundQuizzes);
            }

            if (quizData.imageQuizzes != null)
            {
                quizItems.AddRange(quizData.imageQuizzes);
            }

            Debug.Log($"Loaded {quizItems.Count} quizzes from JSON");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error loading quizzes from JSON: {ex.Message}");
        }
    }

    // Shuffle all quizzes
    public void ShuffleQuizzes()
    {
        int n = quizItems.Count;
        while (n > 1)
        {
            n--;
            int k = Random.Range(0, n + 1);
            QuizItem temp = quizItems[k];
            quizItems[k] = quizItems[n];
            quizItems[n] = temp;
        }

        Debug.Log("Quizzes shuffled");
    }
}
