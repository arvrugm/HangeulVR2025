using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.XR;

public class OCRController : MonoBehaviour
{
    [Header("References")]
    public Camera screenshotCamera; // The camera that will take screenshots


    [SerializeField] private bool useKeyboardInput = true;

    [Header("Screenshot Settings")]
    [SerializeField] private bool saveToDesktop = true;
    [SerializeField] private string screenshotPath = "Screenshots";
    [SerializeField] private int screenshotWidth = 1920;
    [SerializeField] private int screenshotHeight = 1080;
    private string serverUrl = "https://172.172.221.16/ocr";
    private KoreanWordSimilarityChecker koreanWordSimilarityChecker;

    private RenderTexture renderTexture;

    private void Awake()
    {
        koreanWordSimilarityChecker = gameObject.AddComponent<KoreanWordSimilarityChecker>();

    }
    private void Start()
    {
        // Validate camera reference
        if (screenshotCamera == null)
        {
            Debug.LogError("Screenshot camera reference is missing! Please assign it in the inspector.");
            return;
        }
        // Create the render texture
        renderTexture = new RenderTexture(screenshotWidth, screenshotHeight, 24);
        screenshotCamera.targetTexture = renderTexture;
    }



    public void ExamineWriting()
    {
        StartCoroutine(CaptureAndSendCoroutine());
    }

    public async Task<bool> SendDataToServer(string answer, float threshold)
    {
        RenderTexture currentRT = RenderTexture.active;
        RenderTexture.active = renderTexture;

        try
        {
            // Render camera
            screenshotCamera.Render();

            // Create texture and read pixels
            Texture2D screenshot = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
            screenshot.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
            screenshot.Apply();

            // Restore state
            RenderTexture.active = currentRT;

            // Encode to PNG (fix: you said JPEG but used EncodeToPNG)
            byte[] imageBytes = screenshot.EncodeToPNG();

            // Clean up immediately
            Destroy(screenshot);

            // Convert to base64
            string base64Image = Convert.ToBase64String(imageBytes);
            Debug.Log($"Base 64 Image: {base64Image}");

            // Create JSON payload (simplified)
            string jsonPayload = "{\"image\":\"" + base64Image + "\"}";
            Debug.Log(jsonPayload);

            // Send request
            using (UnityWebRequest request = new UnityWebRequest(serverUrl, "POST"))
            {
                request.certificateHandler = new BypassCertificateHandler();

                byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonPayload);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                // FIXED: Replace yield return with async/await
                var operation = request.SendWebRequest();

                // Wait until the request is done
                while (!operation.isDone)
                {
                    await Task.Yield(); // Keeps it on Unity's main thread
                }

                if (request.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        // Parse the JSON response
                        OCRResponse response = JsonUtility.FromJson<OCRResponse>(request.downloadHandler.text);

                        if (response.success)
                        {
                            if (string.IsNullOrEmpty(response.results.text))
                            {
                                Debug.Log("OCR successful but no text was detected in the image.");
                                return false; // Return empty string for no text detected
                            }
                            else
                            {
                                Debug.Log($"OCR detected text: {response.results.text}");
                                Debug.Log($"Confidence level: {response.results.confidence}");

                                string recognizedText = response.results.text.ToString().TrimStart();
                                bool result = koreanWordSimilarityChecker.IsRecognitionCorrect(correctAnswer: answer, recognizedText: recognizedText, threshold: threshold);
                                return result;
                            }
                        }
                        else
                        {
                            Debug.LogError($"OCR request failed: {response.error}");
                            return false; // Return null for server error
                        }
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"Failed to parse OCR response: {e.Message}\nResponse: {request.downloadHandler.text}");
                        return false; // Return null for parsing error
                    }
                }
                else
                {
                    Debug.LogError($"Request failed: {request.error}");
                    return false; // Return null for network error
                }
            }
        }
        catch (System.Exception e)
        {
            // Restore render texture in case of any exception
            RenderTexture.active = currentRT;
            Debug.LogError($"Screenshot or processing failed: {e.Message}");
            return false;
        }
    }


    private IEnumerator CaptureAndSendCoroutine()
    {
        Debug.Log("Try to Sending to Server");
        // Save current state
        RenderTexture currentRT = RenderTexture.active;
        RenderTexture.active = renderTexture;

        // Render camera
        screenshotCamera.Render();

        // Create texture and read pixels
        Texture2D screenshot = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
        screenshot.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        screenshot.Apply();

        // Restore state
        RenderTexture.active = currentRT;

        // Encode to JPEG (much faster than PNG)
        byte[] jpegBytes = screenshot.EncodeToPNG(); // 80% quality is good for OCR

        // Clean up immediately
        Destroy(screenshot);

        // Convert to base64
        string base64Image = Convert.ToBase64String(jpegBytes);
        Debug.Log($"Base 64 Image: {base64Image}");

        // Create payload
        var payload = new { image = base64Image };
        Debug.Log($"Payload: {payload}");

        string jsonPayload = "{\"image\":\"" + base64Image + "\"}";
        Debug.Log(jsonPayload);

        // Send request
        using (UnityWebRequest request = new UnityWebRequest(serverUrl, "POST"))
        {
            request.certificateHandler = new BypassCertificateHandler();

            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonPayload);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                ProcessOCRResponse(request.downloadHandler.text);
                Debug.Log("Succes Sending to Server");
            }
            else
            {
                Debug.LogError($"Request failed: {request.error}");
            }
        }
    }

    [System.Serializable]
    public class OCRResponse
    {
        public bool success;
        public Results results;
        public string error;

        [System.Serializable]
        public class Results
        {
            public string text;
            public float confidence;
        }
    }

    private void ProcessOCRResponse(string responseText)
    {
        try
        {
            // Parse the JSON response
            OCRResponse response = JsonUtility.FromJson<OCRResponse>(responseText);

            if (response.success)
            {
                if (string.IsNullOrEmpty(response.results.text))
                {
                    Debug.Log("OCR successful but no text was detected in the image.");
                    // Handle empty result here
                    // For example:
                    // ShowNoTextDetectedMessage();
                }
                else
                {
                    Debug.Log($"OCR detected text: {response.results.text}");
                    Debug.Log($"Confidence level: {response.results.confidence}");

                    // Handle successful text detection here
                    // For example:
                    ProcessDetectedText(response.results.text, response.results.confidence);
                }
            }
            else
            {
                Debug.LogError($"OCR request failed: {response.error}");
                // Handle server-side error here
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to parse OCR response: {e.Message}\nResponse: {responseText}");
            // Handle parsing error here
        }
    }

    // Example implementation of handling detected text
    private void ProcessDetectedText(string text, float confidence)
    {
        // Only process text if confidence is above a threshold
        if (confidence > 0.8f)
        {
            // Do something with the detected text
            // For example:
            // textDisplay.text = text;

            // You could trigger different game behaviors based on the detected text
            if (text == "아가")
            {
                // Special behavior for this Korean text
                // TriggerSpecialEvent();


            }
        }
        else
        {
            Debug.Log($"Text detected but confidence too low: {confidence}");
            // ShowLowConfidenceMessage();
        }
    }
}


// Add this class to your project
public class BypassCertificateHandler : CertificateHandler
{
    protected override bool ValidateCertificate(byte[] certificateData)
    {
        // Return true to accept the certificate
        return true;
    }
}