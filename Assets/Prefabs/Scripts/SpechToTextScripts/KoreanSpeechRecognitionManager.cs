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


public class KoreanSpeechRecognitionManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Button testFileButton;
    public Button recordButton;
    public TextMeshProUGUI buttonText;
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI debugText;

    [Header("Authentication")]
    public string apiKey = ""; // Your Google Cloud API key

    [Header("Korean Vocabulary Context")]
    [TextArea(5, 15)]
    [SerializeField] private string koreanWordsText = "아이,오이,아가,가구,구두,고기,나,나이,나라,다리,라디오,거리"; // Comma-separated for easy editing

    [Header("Advanced Vocabulary Settings")]
    [SerializeField] private bool useCategories = false;
    [SerializeField] private VocabularyCategory[] vocabularyCategories;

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
    public string testWavFileName = "test-audio.wav";

    [Header("Optimization Settings")]
    public float minimumConfidence = 0.6f; // Lower for Korean recognition
    public int maxRecordingSeconds = 3; // Shorter for single words
    public int requestedSampleRate = 16000; // Optimized for speech
    public int maxContextWords = 500; // Google Cloud limit

    private int actualSampleRate;

    // Private variables
    private HttpClient httpClient;
    private AudioClip recordedClip;
    private bool isRecording = false;
    private bool isProcessing = false;
    private bool isInitialized = false;

    // Optimization: Pre-computed word variations
    private HashSet<string> validWords;
    private Dictionary<string, string> wordVariations;

    async void Start()
    {
        testFileButton.onClick.AddListener(OnTestFileButtonClick);
        recordButton.onClick.AddListener(OnRecordButtonClick);

        testFileButton.interactable = false;
        recordButton.interactable = false;
        ParseKoreanVocabulary();

        LogDebug($"🚀 Optimized Korean Speech Recognition");
        LogDebug($"Platform: {Application.platform}");
        LogDebug($"Vocabulary: {koreanWords.Length} Korean words");

        // Pre-process vocabulary for speed
        PrepareKoreanVocabulary();

        await InitializeOptimizedAsync();
    }

    // Pre-process Korean vocabulary for faster matching
    private void PrepareKoreanVocabulary()
    {
        LogDebug("🔄 Preparing Korean vocabulary...");

        validWords = new HashSet<string>();
        wordVariations = new Dictionary<string, string>();

        foreach (string word in koreanWords)
        {
            validWords.Add(word);

            // Add common variations (spacing, etc.)
            validWords.Add(word.Trim());
            validWords.Add(word.Replace(" ", ""));

            // Map variations back to original word
            wordVariations[word.Trim()] = word;
            wordVariations[word.Replace(" ", "")] = word;
        }

        LogDebug($"✅ Vocabulary prepared: {validWords.Count} variations");
    }
    private void ParseKoreanVocabulary()
    {
        List<string> allWords = new List<string>();

        if (useCategories && vocabularyCategories != null && vocabularyCategories.Length > 0)
        {
            LogDebug("📚 Loading vocabulary from categories...");

            foreach (var category in vocabularyCategories)
            {
                if (!category.enabled) continue;

                if (!string.IsNullOrEmpty(category.words))
                {
                    string[] categoryWords = category.words
                        .Split(',')
                        .Select(w => w.Trim())
                        .Where(w => !string.IsNullOrEmpty(w))
                        .ToArray();

                    allWords.AddRange(categoryWords);
                    LogDebug($"  {category.categoryName}: {categoryWords.Length} words");
                }
            }
        }
        else
        {
            LogDebug("📚 Loading vocabulary from text input...");

            if (!string.IsNullOrEmpty(koreanWordsText))
            {
                allWords.AddRange(koreanWordsText
                    .Split(',')
                    .Select(w => w.Trim())
                    .Where(w => !string.IsNullOrEmpty(w))
                );
            }
        }

        // Remove duplicates and apply limit
        koreanWords = allWords.Distinct().Take(maxContextWords).ToArray();

        if (koreanWords.Length == 0)
        {
            // Fallback to default words
            koreanWords = new string[] { "밭", "하얗다", "달", "말", "삼", "곰", "밥", "잎", "방", "공" };
            LogDebug("⚠️ No vocabulary found, using default words");
        }

        if (koreanWords.Length >= maxContextWords)
        {
            LogDebug($"⚠️ Vocabulary truncated to {maxContextWords} words (Google Cloud limit)");
        }
    }

    private async Task InitializeOptimizedAsync()
    {
        try
        {
            UpdateButtonText("Initializing...");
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
                UpdateButtonText("Record Voice");
                UpdateResult($"✅ Ready! {koreanWords.Length} Korean words loaded");

                testFileButton.interactable = true;
                recordButton.interactable = true;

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
            UpdateButtonText("Error");
            UpdateResult($"Init failed: {e.Message}");
            recordButton.interactable = true;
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
            UpdateButtonText("Testing...");
            UpdateResult("🔄 Loading WAV file...");

            LogDebug($"🎵 Testing WAV file: {testWavFileName}");

            byte[] audioData = await LoadWavFileAsync(testWavFileName);
            if (audioData == null) return;

            string result = await RecognizeOptimizedSpeechAsync(audioData);

            if (string.IsNullOrEmpty(result))
            {
                UpdateResult("🔇 No Korean word detected");
            }
            else
            {
                UpdateResult($"🗣️ Korean: {result}");
            }
        }
        catch (Exception e)
        {
            LogDebug($"❌ Test error: {e.Message}");
            UpdateResult($"Test failed: {e.Message}");
        }
        finally
        {
            isProcessing = false;
            UpdateButtonText("Test WAV File");
        }
    }

    public async void OnRecordButtonClick()
    {
        if (isProcessing) return;

        try
        {
            if (!isInitialized)
            {
                await InitializeOptimizedAsync();
                return;
            }

            if (isRecording)
            {
                await StopRecordingAsync();
            }
            else
            {
                await StartRecordingAsync();
            }
        }
        catch (Exception e)
        {
            LogDebug($"❌ Record error: {e.Message}");
            UpdateResult($"Recording error: {e.Message}");
            ResetToReady();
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
                        // Validate against our Korean vocabulary
                        string validatedResult = ValidateKoreanWord(result);

                        if (!string.IsNullOrEmpty(validatedResult))
                        {
                            LogDebug($"✅ Validated Korean word with {sampleRate} Hz: {validatedResult}");
                            return validatedResult;
                        }
                        else
                        {
                            LogDebug($"⚠️ Unrecognized word: {result} (not in vocabulary)");
                        }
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

    // Validate recognized text against Korean vocabulary
    private string ValidateKoreanWord(string recognizedText)
    {
        if (string.IsNullOrEmpty(recognizedText)) return string.Empty;

        string cleanText = recognizedText.Trim();

        // Direct match
        if (validWords.Contains(cleanText))
        {
            LogDebug($"✅ Direct match: {cleanText}");
            return wordVariations.ContainsKey(cleanText) ? wordVariations[cleanText] : cleanText;
        }

        // Check for partial matches (in case of recognition errors)
        foreach (string word in koreanWords)
        {
            if (cleanText.Contains(word) || word.Contains(cleanText))
            {
                LogDebug($"✅ Partial match: {cleanText} → {word}");
                return word;
            }
        }

        // Calculate similarity with Korean words (for recognition errors)
        foreach (string word in koreanWords)
        {
            float similarity = CalculateSimilarity(cleanText, word);
            if (similarity > 0.7f) // 70% similarity threshold
            {
                LogDebug($"✅ Similar match: {cleanText} → {word} (similarity: {similarity:P})");
                return word;
            }
        }

        LogDebug($"❌ No match for: {cleanText}");
        return string.Empty;
    }

    // Simple similarity calculation for Korean word matching
    private float CalculateSimilarity(string a, string b)
    {
        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return 0f;

        int maxLength = Math.Max(a.Length, b.Length);
        int distance = LevenshteinDistance(a, b);

        return 1f - (float)distance / maxLength;
    }

    private int LevenshteinDistance(string a, string b)
    {
        int[,] matrix = new int[a.Length + 1, b.Length + 1];

        for (int i = 0; i <= a.Length; i++) matrix[i, 0] = i;
        for (int j = 0; j <= b.Length; j++) matrix[0, j] = j;

        for (int i = 1; i <= a.Length; i++)
        {
            for (int j = 1; j <= b.Length; j++)
            {
                int cost = (a[i - 1] == b[j - 1]) ? 0 : 1;
                matrix[i, j] = Math.Min(
                    Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                    matrix[i - 1, j - 1] + cost
                );
            }
        }

        return matrix[a.Length, b.Length];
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

    private async Task StartRecordingAsync()
    {
        if (Microphone.devices.Length == 0)
        {
            UpdateResult("❌ No microphone found");
            return;
        }

        string micName = Microphone.devices[0];
        recordedClip = Microphone.Start(micName, false, maxRecordingSeconds, requestedSampleRate);
        actualSampleRate = recordedClip.frequency;

        isRecording = true;
        UpdateButtonText("Stop Recording");
        UpdateResult($"🎤 Recording Korean word...");

        LogDebug($"✅ Recording: {micName} at {actualSampleRate} Hz");


    }

    private async Task StopRecordingAsync()
    {
        Microphone.End(Microphone.devices[0]);
        isRecording = false;
        isProcessing = true;

        UpdateButtonText("Processing...");
        UpdateResult("🔄 Recognizing Korean...");

        try
        {
            byte[] audioData = AudioClipToBytes(recordedClip);
            string result = await RecognizeOptimizedSpeechAsync(audioData);

            if (string.IsNullOrEmpty(result))
            {
                UpdateResult("🔇 Korean word not recognized");
                LogDebug("💡 Try saying one of: " + string.Join(", ", koreanWords));
            }
            else
            {
                UpdateResult($"🗣️ Korean: {result}");

                // Show which word was recognized
                int wordIndex = Array.IndexOf(koreanWords, result);
                if (wordIndex >= 0)
                {
                    LogDebug($"🎯 Word #{wordIndex + 1} recognized: {result}");
                }
            }
        }
        catch (Exception e)
        {
            LogDebug($"❌ Processing error: {e.Message}");
            UpdateResult($"Processing failed: {e.Message}");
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
        UpdateButtonText("Record Voice");
        testFileButton.interactable = true;
        recordButton.interactable = true;
    }

    private void UpdateButtonText(string text)
    {
        if (buttonText != null) buttonText.text = text;
    }

    private void UpdateResult(string text)
    {
        if (resultText != null)
        {
            resultText.text = text;
            resultText.color = text.Contains("❌") ? Color.red :
                              text.Contains("✅") || text.Contains("🗣️") ? Color.green : Color.white;
        }
    }

    private void LogDebug(string message)
    {
        Debug.Log($"[OptimizedKorean] {message}");

        if (debugText != null)
        {
            string[] lines = debugText.text.Split('\n');
            string newText = message + "\n";

            int maxLines = 8; // Reduced for better performance
            if (lines.Length >= maxLines)
            {
                for (int i = 1; i < maxLines; i++)
                {
                    newText += lines[i] + "\n";
                }
            }
            else
            {
                newText += debugText.text;
            }

            debugText.text = newText.TrimEnd('\n');
        }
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
}