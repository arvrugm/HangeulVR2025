using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Whisper;
using Whisper.Utils;
public delegate void OnResultVoiceRecognitionDelegate(bool isCorrectResult);
public class VoiceQuestionRecognition : MonoBehaviour
{
    public WhisperManager whisper;
    public MicrophoneRecord microphoneRecord;
    public event OnResultVoiceRecognitionDelegate OnResultVoiceRecognition;

    private KoreanWordSimilarityChecker koreanWordSimilarityChecker;

    private string answer = "";
    private float threshold = 0.8f;



    private void Awake()
    {
        koreanWordSimilarityChecker = gameObject.AddComponent<KoreanWordSimilarityChecker>();

    }

    public void OnStartRecord()
    {
        microphoneRecord.StartRecord();

    }

    public async Task<bool> OnStopRecord(string keyAnswer, float similarityThreshold)
    {
        answer = keyAnswer;
        threshold = similarityThreshold;
        // AudioChunk? recordedAudio = microphoneRecord.StopRecord();

        // if (recordedAudio != null)
        // {

        //     var res = await whisper.GetTextAsync(recordedAudio.Value.Data, recordedAudio.Value.Frequency, recordedAudio.Value.Channels);
        //     if (res == null)
        //         return false;
        //     var text = res.Result.ToString().TrimStart();
        //     Debug.Log("Result: " + text);
        //     // bool result = koreanWordSimilarityChecker.IsRecognitionCorrect(correctAnswer: answer, recognizedText: text, threshold: threshold);
        //     return true;
        // }
        // else
        // {
        //     return false;
        // }

        return false;

    }





}
