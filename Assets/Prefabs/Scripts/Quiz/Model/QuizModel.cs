using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class QuizItem
{
    public string id;
    public int scoreValue;
    public string instruction;


}

// Type 1: Text question with multiple choice
[System.Serializable]
public class TextMultipleChoiceQuiz : QuizItem
{
    public string questionText;
    public string questionSound;

    public string[] answerOptions;
    public int correctAnswerIndex;

    public string[] answerSounds;


    // Other overridden methods...
}

// Type 2: Sound question with voice answer
[System.Serializable]
public class SoundVoiceQuiz : QuizItem
{
    public string audioClipPath;
    public string expectedVoiceResponse;
    public string imagePath;


    // Other overridden methods...
}

// Type 3: Image with drawing answer
[System.Serializable]
public class ImageDrawingQuiz : QuizItem
{
    public string imagePath;
    public string expectedCharacter;

    public float imageRelativeWidth;

    public float imageRelativeHeight;


    // Other overridden methods...
}

public class QuizData
{
    public TextMultipleChoiceQuiz[] textQuizzes;
    public SoundVoiceQuiz[] soundQuizzes;
    public ImageDrawingQuiz[] imageQuizzes;
}