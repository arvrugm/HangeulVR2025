using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class VRButtonHandler : MonoBehaviour
{
    [SerializeField] private string targetSceneName;
    [SerializeField] private string targetSpawnPointName = "PlayerSpawnPoint";

    // Optional fade settings
    [SerializeField] private bool useFadeTransition = true;
    [SerializeField] private float fadeDuration = 0.5f;

    public void OnTapData()
    {

    }





    public void OnButtonTapped()
    {
        // No need to keep a direct reference to GameManager
        // Access it through the static Instance
        if (GameManager.Instance != null)
        {
            if (useFadeTransition)
            {
                StartCoroutine(FadeAndLoadScene());
            }
            else
            {
                // Load scene directly
                GameManager.Instance.SwitchSceneToPosition(targetSceneName, targetSpawnPointName);
            }
        }
    }

    private System.Collections.IEnumerator FadeAndLoadScene()
    {
        // Trigger fade out - example using a static FadeManager class
        VRFadeManager.FadeOut(fadeDuration);

        // Wait for fade to complete
        yield return new WaitForSeconds(fadeDuration);

        // Switch scene
        GameManager.Instance.SwitchSceneToPosition(targetSceneName, targetSpawnPointName);
        Debug.Log("Eksekusi Nggak");

        // Wait a moment for scene to start loading
        // yield return new WaitForSeconds(fadeDuration + 1f);
        Debug.Log("Apakah Masih");

        // Fade back in
        VRFadeManager.FadeIn(fadeDuration, true);
    }


}