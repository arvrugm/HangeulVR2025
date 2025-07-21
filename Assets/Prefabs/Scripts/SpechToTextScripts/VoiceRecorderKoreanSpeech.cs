using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Threading.Tasks;
using System;
using System.IO;
using UnityEngine.Networking;
using Cysharp.Net.Http;
using System.Net.Http;
using System.Text;
using System.Collections.Generic;
using System.Linq;

// Optimized JSON classes with context support
[System.Serializable]
public class OptimizedSpeechContext
{
    public string[] phrases; // Hint words for better recognition
}

[System.Serializable]
public class OptimizedSpeechConfig
{
    public string encoding = "LINEAR16";
    public int sampleRateHertz = 44100;
    public string languageCode = "ko-KR";
    public bool enableAutomaticPunctuation = false;
    public string model = "command_and_search"; // Optimized for short words
    public bool useEnhanced = true;
    public OptimizedSpeechContext[] speechContexts; // Context hints
    public int maxAlternatives = 1; // Speed optimization
    public bool enableWordTimeOffsets = false; // Speed optimization
}

[System.Serializable]
public class OptimizedSpeechAudio
{
    public string content;
}

[System.Serializable]
public class OptimizedSpeechRequest
{
    public OptimizedSpeechConfig config;
    public OptimizedSpeechAudio audio;
}

[System.Serializable]
public class OptimizedSpeechAlternative
{
    public string transcript;
    public float confidence;
}

[System.Serializable]
public class OptimizedSpeechResult
{
    public OptimizedSpeechAlternative[] alternatives;
}

[System.Serializable]
public class OptimizedSpeechResponse
{
    public OptimizedSpeechResult[] results;
}

public class VoiceRecorderKoreanSpeech : MonoBehaviour
{
    [Header("UI Elements")]

    private KoreanWordSimilarityChecker koreanWordSimilarityChecker;

    [Header("Authentication")]
    private string apiKey = "AIzaSyAUyWkibwzUXWwBFnD-EZxg1kEMyiIGqcM"; // Your Google Cloud API key

    [Header("Korean Vocabulary Context")]
    [TextArea(5, 15)]
    private string koreanWordsModul123 = "아이,오이,아가,가구,구두,고기,나,나이,나라,다리,라디오,거리,나무,모자,다리미,바나나,버스,바지,사자,서류,시소,여자,휴지,주스"; // Comma-separated for easy editing
    private string koreanWordsModul45 = "무지개,베개,얘기,시계,사과,화가,돼지,교회,더워요,스웨터,가위,가위,의자,티셔츠,카메라,토마토,아파트,포도,토끼,코끼리,메뚜기,뿌리,아빠,쓰레기,찌개";

    private string koreanWordsModul6 = "수박,부엌,밖,눈,산,숟가락,옷,있다,낮,꽃,밭,하얗다,달,말,삼,곰,밥,잎,방,공";

    [Header("Advanced Vocabulary Settings")]
    private bool useCategories = false;

    // Runtime parsed words
    private string[] koreanWords;

    [System.Serializable]
    public class VocabularyCategory
    {
        public string categoryName;
        [TextArea(2, 5)]
        public string words; // Comma-separated words for this category
        public bool enabled = true;
    }

    [Header("Settings")]
    public string testWavFileName = "audio-kor.wav";

    [Header("Optimization Settings")]
    public float minimumConfidence = 0.6f; // Lower for Korean recognition
    public int maxRecordingSeconds = 3; // Shorter for single words
    public int requestedSampleRate = 22050; // Optimized for speech
    public int maxContextWords = 500; // Google Cloud limit

    private int actualSampleRate;

    // Private variables
    private HttpClient httpClient;
    private AudioClip recordedClip;
    private bool isRecording = false;
    private bool isProcessing = false;
    private bool isInitialized = false;



    private void Awake()
    {
        koreanWordSimilarityChecker = gameObject.AddComponent<KoreanWordSimilarityChecker>();
    }

    async void Start()
    {


        LogDebug($"🚀 Optimized Korean Speech Recognition");
        LogDebug($"Platform: {Application.platform}");

        // Parse vocabulary from text or categories
        ParseKoreanVocabulary();

        LogDebug($"Vocabulary: {koreanWords.Length} Korean words");



        await InitializeOptimizedAsync();
    }

    // Parse Korean vocabulary from text input or categories
    private void ParseKoreanVocabulary()
    {
        List<string> allWords = new List<string>();


        LogDebug("📚 Loading vocabulary from text input...");

        if (!string.IsNullOrEmpty(koreanWordsModul123))
        {
            allWords.AddRange(koreanWordsModul123
                .Split(',')
                .Select(w => w.Trim())
                .Where(w => !string.IsNullOrEmpty(w))
            );
        }
        if (!string.IsNullOrEmpty(koreanWordsModul45))
        {
            allWords.AddRange(koreanWordsModul45
                .Split(',')
                .Select(w => w.Trim())
                .Where(w => !string.IsNullOrEmpty(w))
            );
        }
        if (!string.IsNullOrEmpty(koreanWordsModul6))
        {
            allWords.AddRange(koreanWordsModul6
                .Split(',')
                .Select(w => w.Trim())
                .Where(w => !string.IsNullOrEmpty(w))
            );
        }

        Debug.Log(allWords);


        // Remove duplicates and apply limit
        koreanWords = allWords.Distinct().Take(maxContextWords).ToArray();
        Debug.Log("korean Words: " + koreanWords);

        if (koreanWords.Length == 0)
        {
            // Fallback to default word
            LogDebug("⚠️ No vocabulary found, using default words");
        }

        if (koreanWords.Length >= maxContextWords)
        {
            LogDebug($"⚠️ Vocabulary truncated to {maxContextWords} words (Google Cloud limit)");
        }
    }

    // Pre-process Korean vocabulary for faster matching


    private async Task InitializeOptimizedAsync()
    {
        try
        {

            LogDebug("🔄 Initializing optimized speech recognition...");

            // Create optimized YAHO client
            CreateOptimizedClient();

            // Validate API key
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new Exception("API key required! Please add your Google Cloud API key.");
            }

            // Quick connectivity test
            bool testResult = await TestConnectionAsync();

            if (testResult)
            {
                isInitialized = true;




                LogDebug("🎉 Optimized initialization complete!");
            }
            else
            {
                throw new Exception("Connection test failed");
            }
        }
        catch (Exception e)
        {
            LogDebug($"❌ Initialization failed: {e.Message}");


        }
    }

    private void CreateOptimizedClient()
    {
        try
        {
            LogDebug("🔧 Creating optimized YAHO client...");

            var yahoHandler = new YetAnotherHttpHandler();
            httpClient = new HttpClient(yahoHandler);

            // Optimization: Set timeouts
            httpClient.Timeout = TimeSpan.FromSeconds(10);

            LogDebug("✅ Optimized client created");
        }
        catch (Exception e)
        {
            LogDebug($"❌ Client creation failed: {e.Message}");
            throw;
        }
    }

    private async Task<bool> TestConnectionAsync()
    {
        try
        {
            LogDebug("🔄 Testing connection...");

            var response = await httpClient.GetAsync("https://www.google.com");
            LogDebug($"✅ Connection test: {response.StatusCode}");
            return response.IsSuccessStatusCode;
        }
        catch (Exception e)
        {
            LogDebug($"❌ Connection test failed: {e.Message}");
            return false;
        }
    }

    public async void OnTestFileButtonClick()
    {
        if (isProcessing) return;

        try
        {
            isProcessing = true;


            LogDebug($"🎵 Testing WAV file: {testWavFileName}");

            byte[] audioData = await LoadWavFileAsync(testWavFileName);
            if (audioData == null) return;

            string result = await RecognizeOptimizedSpeechAsync(audioData);


        }
        catch (Exception e)
        {
            LogDebug($"❌ Test error: {e.Message}");

        }
        finally
        {
            isProcessing = false;

        }
    }

    public async Task<(bool? isCorrect, float similarityScore)> OnRecordButtonClick(string keyAnswer = "", float threshold = 0)
    {
        if (isProcessing) return (null, 0);

        try
        {
            if (!isInitialized)
            {
                await InitializeOptimizedAsync();
                return (null, 0);
            }

            if (isRecording)
            {
                var result = await StopRecordingAsync(keyAnswer: keyAnswer, threshold: threshold);
                return result;
            }
            else
            {
                StartRecording();
                return (null, 0);
            }
        }
        catch (Exception e)
        {
            LogDebug($"❌ Record error: {e.Message}");

            ResetToReady();
            return (null, 0);
        }
    }

    // Optimized speech recognition with Korean context
    private async Task<string> RecognizeOptimizedSpeechAsync(byte[] audioData)
    {
        try
        {
            LogDebug($"🔄 Optimized Korean speech recognition...");
            LogDebug($"   Audio size: {audioData.Length} bytes");
            LogDebug($"   Using {koreanWords.Length} context words");

            string audioBase64 = Convert.ToBase64String(audioData);

            // Optimization: Try most common sample rates first
            int[] sampleRates = { 16000, actualSampleRate, 44100, 48000 }; // Reordered for speed

            foreach (int sampleRate in sampleRates.Distinct()) // Remove duplicates
            {
                try
                {
                    LogDebug($"🔄 Trying sample rate: {sampleRate} Hz");

                    var speechRequest = new OptimizedSpeechRequest
                    {
                        config = new OptimizedSpeechConfig
                        {
                            encoding = "LINEAR16",
                            sampleRateHertz = sampleRate,
                            languageCode = "ko-KR",
                            enableAutomaticPunctuation = false,
                            model = "command_and_search", // Best for single words
                            useEnhanced = true,
                            maxAlternatives = 1, // Speed optimization
                            enableWordTimeOffsets = false, // Speed optimization
                            speechContexts = new OptimizedSpeechContext[]
                            {
                                new OptimizedSpeechContext
                                {
                                    phrases = koreanWords // Context hints for accuracy
                                }
                            }
                        },
                        audio = new OptimizedSpeechAudio
                        {
                            content = audioBase64
                        }
                    };

                    string result = await SendOptimizedSpeechRequestAsync(speechRequest);

                    if (!string.IsNullOrEmpty(result))
                    {
                        return result;
                    }
                }
                catch (Exception e)
                {
                    LogDebug($"❌ Sample rate {sampleRate} Hz failed: {e.Message}");
                    continue;
                }
            }

            LogDebug("❌ No valid Korean words recognized");
            return string.Empty;
        }
        catch (Exception e)
        {
            LogDebug($"❌ Recognition error: {e.Message}");
            throw;
        }
    }




    // Optimized request sending
    private async Task<string> SendOptimizedSpeechRequestAsync(OptimizedSpeechRequest speechRequest)
    {
        try
        {
            string json = JsonUtility.ToJson(speechRequest);
            LogDebug($"📡 Sending optimized request...");

            var content = new StringContent(json, Encoding.UTF8, "application/json");
            string url = $"https://speech.googleapis.com/v1/speech:recognize?key={apiKey}";

            var response = await httpClient.PostAsync(url, content);

            if (response.IsSuccessStatusCode)
            {
                string responseText = await response.Content.ReadAsStringAsync();
                LogDebug($"✅ Response received");

                OptimizedSpeechResponse speechResponse = JsonUtility.FromJson<OptimizedSpeechResponse>(responseText);

                if (speechResponse.results != null && speechResponse.results.Length > 0 &&
                    speechResponse.results[0].alternatives != null && speechResponse.results[0].alternatives.Length > 0)
                {
                    string transcript = speechResponse.results[0].alternatives[0].transcript;
                    float confidence = speechResponse.results[0].alternatives[0].confidence;

                    LogDebug($"📝 Raw result: '{transcript}' (Confidence: {confidence:P})");
                    // Apply confidence filter
                    minimumConfidence = GetOptimalConfidence(transcript.Trim());
                    if (confidence >= minimumConfidence)
                    {
                        return transcript;
                    }
                    else
                    {
                        LogDebug($"⚠️ Low confidence: {confidence:P} < {minimumConfidence:P}");
                        return string.Empty;
                    }
                }

                LogDebug("No speech found in response");
                return string.Empty;
            }
            else
            {
                LogDebug($"❌ Request failed: {response.StatusCode}");
                string errorContent = await response.Content.ReadAsStringAsync();
                LogDebug($"Error: {errorContent}");
                throw new Exception($"Request failed: {response.StatusCode}");
            }
        }
        catch (Exception e)
        {
            LogDebug($"❌ Request error: {e.Message}");
            throw;
        }
    }

    // Optimized helper methods
    private async Task<byte[]> LoadWavFileAsync(string fileName)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, fileName);

        try
        {
#if UNITY_EDITOR
            return await File.ReadAllBytesAsync(filePath);
#elif UNITY_ANDROID
            using (UnityWebRequest request = UnityWebRequest.Get(filePath))
            {
                var operation = request.SendWebRequest();
                while (!operation.isDone)
                {
                    await Task.Yield();
                }
                return request.result == UnityWebRequest.Result.Success ? request.downloadHandler.data : null;
            }
#endif
        }
        catch (Exception e)
        {
            LogDebug($"❌ File loading error: {e.Message}");
            return null;
        }
    }

    private void StartRecording()
    {
        if (Microphone.devices.Length == 0)
        {

            return;
        }

        string micName = Microphone.devices[0];
        recordedClip = Microphone.Start(micName, false, maxRecordingSeconds, requestedSampleRate);
        actualSampleRate = recordedClip.frequency;

        isRecording = true;


        LogDebug($"✅ Recording: {micName} at {actualSampleRate} Hz");


    }

    private async Task<(bool isCorrect, float similarityScore)> StopRecordingAsync(string keyAnswer = "", float threshold = 0)
    {
        Microphone.End(Microphone.devices[0]);
        isRecording = false;
        isProcessing = true;



        try
        {
            byte[] audioData = AudioClipToBytes(recordedClip);
            string result = await RecognizeOptimizedSpeechAsync(audioData);

            if (string.IsNullOrEmpty(result))
            {

                LogDebug("💡 Try saying one of: " + string.Join(", ", koreanWords));
                return (false, 0);
            }
            else
            {
                string finalResult = result.ToString().TrimStart();
                Debug.Log("Yang terbaca: " + finalResult);

                // Show which word was recognized
                int wordIndex = Array.IndexOf(koreanWords, result);
                if (wordIndex >= 0)
                {
                    LogDebug($"🎯 Word #{wordIndex + 1} recognized: {result}");
                }
                var (answerBoolean, similarityScore) = koreanWordSimilarityChecker.IsRecognitionCorrect(correctAnswer: keyAnswer, recognizedText: finalResult, threshold: threshold);
                return (answerBoolean, similarityScore);
            }
        }
        catch (Exception e)
        {
            LogDebug($"❌ Processing error: {e.Message}");

            return (false, 0);
        }
        finally
        {
            ResetToReady();
        }
    }

    // Optimized audio conversion
    private byte[] AudioClipToBytes(AudioClip clip)
    {
        float[] samples = new float[clip.samples];
        clip.GetData(samples, 0);

        byte[] audioData = new byte[samples.Length * 2];
        for (int i = 0; i < samples.Length; i++)
        {
            short sample = (short)(Mathf.Clamp(samples[i], -1f, 1f) * 32767);
            audioData[i * 2] = (byte)(sample & 0xFF);
            audioData[i * 2 + 1] = (byte)((sample >> 8) & 0xFF);
        }
        return audioData;
    }


    private void ResetToReady()
    {
        isProcessing = false;
        isRecording = false;


    }




    private void LogDebug(string message)
    {
        Debug.Log($"[OptimizedKorean] {message}");


    }

    void OnDestroy()
    {
        if (isRecording && Microphone.devices.Length > 0)
        {
            Microphone.End(Microphone.devices[0]);
        }

        httpClient?.Dispose();
        LogDebug("🧹 Optimized cleanup completed");
    }

    // Debug method to show vocabulary
    [ContextMenu("Show Korean Vocabulary")]
    public void ShowVocabulary()
    {
        LogDebug("📚 Korean Vocabulary:");
        for (int i = 0; i < koreanWords.Length; i++)
        {
            LogDebug($"   {i + 1}. {koreanWords[i]}");
        }
    }

    public float GetOptimalConfidence(string recognizedText)
    {
        // Korean single syllables need lower confidence
        if (recognizedText.Length <= 2) return 0.45f;
        // Multi-syllable words can use higher confidence  
        if (recognizedText.Length >= 4) return 0.65f;
        return minimumConfidence;
    }
}

