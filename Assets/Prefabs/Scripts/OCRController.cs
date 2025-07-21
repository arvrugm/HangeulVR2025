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
    public void SetupOCR()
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

    public (bool isCorrect, string message) StartCapture()
    {
        StartCoroutine(CaptureAndSendCoroutine());
        return (true, "makan");
    }





    public async Task<(bool isCorrect, string message)> SendDataToServer(string answer, float threshold)
    {
        RenderTexture currentRT = RenderTexture.active;

        RenderTexture.active = renderTexture;

        try
        {
            // Render camera
            screenshotCamera.Render();


            Texture2D screenshot = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB565, false);
            screenshot.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
            screenshot.Apply();

            // Restore state
            RenderTexture.active = currentRT;

            await Task.Yield(); // Wait one frame

            // Frame 2: Encode
            byte[] imageBytes = screenshot.EncodeToJPG(85);

            await Task.Yield(); // Wait one frame  

            // Clean up immediately
            Destroy(screenshot);
            // Get desktop path (works on Mac, Windows, Linux)

            string base64Image = null;

            // Convert to base64
            await Task.Run(() =>
           {
               base64Image = Convert.ToBase64String(imageBytes);
           });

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
                                return (false, "OCR successful but no text was detected in the image."); // Return empty string for no text detected
                            }
                            else
                            {
                                Debug.Log($"OCR detected text: {response.results.text}");
                                Debug.Log($"Confidence level: {response.results.confidence}");

                                string recognizedText = response.results.text.ToString().TrimStart();
                                var (result, similarityScore) = koreanWordSimilarityChecker.IsRecognitionCorrect(correctAnswer: answer, recognizedText: recognizedText, threshold: threshold);
                                return (result, $"OCR detected text: {response.results.text} " + $"Confidence level: {response.results.confidence}");
                            }
                        }
                        else
                        {
                            Debug.LogError($"OCR request failed: {response.error}");
                            return (false, $"OCR request failed: {response.error}"); // Return null for server error
                        }
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"Failed to parse OCR response: {e.Message}\nResponse: {request.downloadHandler.text}");
                        return (false, $"Failed to parse OCR response: {e.Message}\nResponse: {request.downloadHandler.text}"); // Return null for parsing error
                    }
                }
                else
                {
                    Debug.LogError($"Request failed: {request.error}");
                    return (false, $"Request failed: {request.error}"); // Return null for network error
                }
            }
        }
        catch (System.Exception e)
        {
            // Restore render texture in case of any exception
            RenderTexture.active = currentRT;
            Debug.LogError($"Screenshot or processing failed: {e.Message}");
            return (false, $"Screenshot or processing failed: {e.Message}");
        }
    }

    public async Task<(bool isCorrect, string message)> SendDataToServerUltraOptimized(string answer, float threshold)
    {
        RenderTexture currentRT = RenderTexture.active;

        // Use smaller render texture for OCR (OCR doesn't need 4K images)
        RenderTexture smallRT = new RenderTexture(900, 600, 24, RenderTextureFormat.RGB565); // Smaller + compressed format
        RenderTexture.active = smallRT;

        try
        {
            // Render to smaller texture
            RenderTexture originalTarget = screenshotCamera.targetTexture;
            screenshotCamera.targetTexture = smallRT;
            screenshotCamera.Render();
            screenshotCamera.targetTexture = originalTarget;

            // Read pixels
            Texture2D screenshot = new Texture2D(smallRT.width, smallRT.height, TextureFormat.RGB24, false);
            screenshot.ReadPixels(new Rect(0, 0, smallRT.width, smallRT.height), 0, 0);
            screenshot.Apply();

            RenderTexture.active = currentRT;

            // MAIN THREAD: PNG encoding must stay here
            byte[] imageBytes = screenshot.EncodeToPNG();

            // Background processing
            string base64Image = null;
            await Task.Run(() =>
            {
                base64Image = Convert.ToBase64String(imageBytes);
            });
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

            // Create filename with timestamp
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string fileName = $"screenshot_{timestamp}.png";

            // Combine paths
            string fullPath = Path.Combine(desktopPath, fileName);

            try
            {
                // Save the file
                File.WriteAllBytes(fullPath, imageBytes);
                Debug.Log($"Screenshot saved to: {fullPath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to save screenshot: {e.Message}");
            }

            Destroy(screenshot);
            Destroy(smallRT);

            // Rest of your web request code...
            string jsonPayload = "{\"image\":\"" + base64Image + "\"}";

            // Continue with web request (same as above)...
            using (UnityWebRequest request = new UnityWebRequest(serverUrl, "POST"))
            {
                request.certificateHandler = new BypassCertificateHandler();

                byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonPayload);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                var tcs = new TaskCompletionSource<bool>();
                var operation = request.SendWebRequest();
                operation.completed += _ => tcs.SetResult(true);
                await tcs.Task;

                // Handle response (same as above)...
                if (request.result == UnityWebRequest.Result.Success)
                {
                    OCRResponse response = JsonUtility.FromJson<OCRResponse>(request.downloadHandler.text);

                    if (response.success && !string.IsNullOrEmpty(response.results.text))
                    {
                        string recognizedText = response.results.text.ToString().TrimStart();
                        var (result, similarityScore) = koreanWordSimilarityChecker.IsRecognitionCorrect(correctAnswer: answer, recognizedText: recognizedText, threshold: threshold);
                        return (result, $"OCR detected text: {response.results.text} Confidence: {response.results.confidence}");
                    }
                    else
                    {
                        return (false, "OCR successful but no text detected");
                    }
                }
                else
                {
                    return (false, $"Request failed: {request.error}");
                }
            }
        }
        catch (System.Exception e)
        {
            RenderTexture.active = currentRT;
            Debug.LogError($"Screenshot failed: {e.Message}");
            return (false, $"Screenshot failed: {e.Message}");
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
        string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

        // Create filename with timestamp
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        string fileName = $"screenshot_{timestamp}.png";

        // Combine paths
        string fullPath = Path.Combine(desktopPath, fileName);

        try
        {
            // Save the file
            File.WriteAllBytes(fullPath, jpegBytes);
            Debug.Log($"Screenshot saved to: {fullPath}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Failed to save screenshot: {e.Message}");
        }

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