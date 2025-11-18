using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System;
using System.Text.RegularExpressions;
using UnityEngine;

public class KoreanWordSimilarityChecker : MonoBehaviour
{
    // [Header("Similarity Settings")]
    // [SerializeField] private bool enableTextCleaning = true;
    // [SerializeField] private float defaultThreshold = 0.8f;

    // /// <summary>
    // /// Clean Korean text by removing noise characters from speech recognition
    // /// </summary>
    // private string CleanKoreanText(string text)
    // {
    //     if (string.IsNullOrEmpty(text))
    //         return string.Empty;

    //     // Remove common speech recognition noise characters
    //     var noisePattern = new Regex(@"[~`!@#$%^&*()_+=\[\]{}|\\:"";'<>?/]");
    //     text = noisePattern.Replace(text, "");

    //     // Keep only Hangul characters, spaces, and basic punctuation
    //     var keepPattern = new Regex(@"[^가-힣\s.,!?\-]");
    //     text = keepPattern.Replace(text, "");

    //     // Clean up extra spaces
    //     var spacePattern = new Regex(@"\s+");
    //     text = spacePattern.Replace(text, " ").Trim();

    //     return text;
    // }

    // /// <summary>
    // /// Calculate similarity between two Korean texts using multiple methods
    // /// </summary>
    // private float CalculateKoreanSimilarity(string correct, string recognized)
    // {
    //     if (string.IsNullOrEmpty(correct) || string.IsNullOrEmpty(recognized))
    //         return 0f;

    //     // Clean both texts if cleaning is enabled
    //     if (enableTextCleaning)
    //     {
    //         correct = CleanKoreanText(correct);
    //         recognized = CleanKoreanText(recognized);
    //     }

    //     // Early return if texts are identical after cleaning
    //     if (correct.Equals(recognized, StringComparison.OrdinalIgnoreCase))
    //         return 1f;

    //     // Method 1: Character-level similarity (good for Korean)
    //     float charSimilarity = CalculateCharacterSimilarity(correct, recognized);

    //     // Method 2: Jaro-Winkler similarity (handles character order changes)
    //     float jaroSimilarity = CalculateJaroWinklerSimilarity(correct, recognized);

    //     // Method 3: Longest Common Subsequence ratio
    //     float lcsSimilarity = CalculateLCSSimilarity(correct, recognized);

    //     // Weighted combination (adjust weights as needed)
    //     return (charSimilarity * 0.4f) + (jaroSimilarity * 0.4f) + (lcsSimilarity * 0.2f);
    // }

    // /// <summary>
    // /// Public method to check if recognition result is correct
    // /// </summary>
    // public (bool isCorrect, float similarityScore) IsRecognitionCorrect(string correctAnswer, string recognizedText, float threshold = -1f)
    // {
    //     if (threshold < 0) threshold = defaultThreshold;

    //     float similarity = CalculateKoreanSimilarity(correctAnswer, recognizedText);

    //     // Debug logging (optional)
    //     if (enableTextCleaning)
    //     {
    //         string cleanCorrect = CleanKoreanText(correctAnswer);
    //         string cleanRecognized = CleanKoreanText(recognizedText);
    //         Debug.Log($"Original: '{correctAnswer}' vs '{recognizedText}'");
    //         Debug.Log($"Cleaned: '{cleanCorrect}' vs '{cleanRecognized}'");
    //         Debug.Log($"Similarity: {similarity:F3}, Threshold: {threshold:F3}, Result: {similarity >= threshold}");
    //     }

    //     return (similarity >= threshold, similarity);
    // }

    // /// <summary>
    // /// Get detailed similarity breakdown for debugging
    // /// </summary>
    // public SimilarityResult GetDetailedSimilarity(string correctAnswer, string recognizedText)
    // {
    //     if (string.IsNullOrEmpty(correctAnswer) || string.IsNullOrEmpty(recognizedText))
    //         return new SimilarityResult { OverallSimilarity = 0f };

    //     string originalCorrect = correctAnswer;
    //     string originalRecognized = recognizedText;

    //     // Clean texts if enabled
    //     if (enableTextCleaning)
    //     {
    //         correctAnswer = CleanKoreanText(correctAnswer);
    //         recognizedText = CleanKoreanText(recognizedText);
    //     }

    //     // Calculate individual similarities
    //     float charSim = CalculateCharacterSimilarity(correctAnswer, recognizedText);
    //     float jaroSim = CalculateJaroWinklerSimilarity(correctAnswer, recognizedText);
    //     float lcsSim = CalculateLCSSimilarity(correctAnswer, recognizedText);
    //     float overall = (charSim * 0.4f) + (jaroSim * 0.4f) + (lcsSim * 0.2f);

    //     return new SimilarityResult
    //     {
    //         OriginalCorrect = originalCorrect,
    //         OriginalRecognized = originalRecognized,
    //         CleanedCorrect = correctAnswer,
    //         CleanedRecognized = recognizedText,
    //         CharacterSimilarity = charSim,
    //         JaroWinklerSimilarity = jaroSim,
    //         LCSSimilarity = lcsSim,
    //         OverallSimilarity = overall,
    //         WasTextCleaned = enableTextCleaning
    //     };
    // }

    // /// <summary>
    // /// Simple character-by-character comparison
    // /// </summary>
    // private float CalculateCharacterSimilarity(string s1, string s2)
    // {
    //     int maxLength = Math.Max(s1.Length, s2.Length);
    //     if (maxLength == 0) return 1f;

    //     int matches = 0;
    //     int minLength = Math.Min(s1.Length, s2.Length);

    //     for (int i = 0; i < minLength; i++)
    //     {
    //         if (s1[i] == s2[i])
    //             matches++;
    //     }

    //     return (float)matches / maxLength;
    // }

    // /// <summary>
    // /// Jaro-Winkler similarity algorithm (good for Korean text)
    // /// </summary>
    // private float CalculateJaroWinklerSimilarity(string s1, string s2)
    // {
    //     if (s1 == s2) return 1f;
    //     if (string.IsNullOrEmpty(s1) || string.IsNullOrEmpty(s2)) return 0f;

    //     int matchWindow = Math.Max(s1.Length, s2.Length) / 2 - 1;
    //     if (matchWindow < 0) matchWindow = 0;

    //     bool[] s1Matches = new bool[s1.Length];
    //     bool[] s2Matches = new bool[s2.Length];

    //     int matches = 0;
    //     int transpositions = 0;

    //     // Find matches
    //     for (int i = 0; i < s1.Length; i++)
    //     {
    //         int start = Math.Max(0, i - matchWindow);
    //         int end = Math.Min(i + matchWindow + 1, s2.Length);

    //         for (int j = start; j < end; j++)
    //         {
    //             if (s2Matches[j] || s1[i] != s2[j]) continue;
    //             s1Matches[i] = true;
    //             s2Matches[j] = true;
    //             matches++;
    //             break;
    //         }
    //     }

    //     if (matches == 0) return 0f;

    //     // Find transpositions
    //     int k = 0;
    //     for (int i = 0; i < s1.Length; i++)
    //     {
    //         if (!s1Matches[i]) continue;
    //         while (!s2Matches[k]) k++;
    //         if (s1[i] != s2[k]) transpositions++;
    //         k++;
    //     }

    //     float jaro = ((float)matches / s1.Length + (float)matches / s2.Length +
    //                  (matches - transpositions / 2f) / matches) / 3f;

    //     // Jaro-Winkler modification
    //     if (jaro < 0.7f) return jaro;

    //     int prefix = 0;
    //     for (int i = 0; i < Math.Min(s1.Length, s2.Length) && i < 4; i++)
    //     {
    //         if (s1[i] == s2[i]) prefix++;
    //         else break;
    //     }

    //     return jaro + (0.1f * prefix * (1f - jaro));
    // }

    // /// <summary>
    // /// Longest Common Subsequence similarity
    // /// </summary>
    // private float CalculateLCSSimilarity(string s1, string s2)
    // {
    //     int lcsLength = LongestCommonSubsequence(s1, s2);
    //     int maxLength = Math.Max(s1.Length, s2.Length);
    //     return maxLength == 0 ? 1f : (float)lcsLength / maxLength;
    // }

    // private int LongestCommonSubsequence(string s1, string s2)
    // {
    //     int[,] dp = new int[s1.Length + 1, s2.Length + 1];

    //     for (int i = 1; i <= s1.Length; i++)
    //     {
    //         for (int j = 1; j <= s2.Length; j++)
    //         {
    //             if (s1[i - 1] == s2[j - 1])
    //                 dp[i, j] = dp[i - 1, j - 1] + 1;
    //             else
    //                 dp[i, j] = Math.Max(dp[i - 1, j], dp[i, j - 1]);
    //         }
    //     }

    //     return dp[s1.Length, s2.Length];
    // }
}

/// <summary>
/// Detailed similarity result for debugging and analysis
/// </summary>
[System.Serializable]
public class SimilarityResult
{
    public string OriginalCorrect;
    public string OriginalRecognized;
    public string CleanedCorrect;
    public string CleanedRecognized;
    public float CharacterSimilarity;
    public float JaroWinklerSimilarity;
    public float LCSSimilarity;
    public float OverallSimilarity;
    public bool WasTextCleaned;
}
