using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class KoreanSimilarityAlgorithm : MonoBehaviour
{
    // ===== Hangul syllable math (Unicode) =====
    const int SBase = 0xAC00, LBase = 0x1100, VBase = 0x1161, TBase = 0x11A7;
    const int LCount = 19, VCount = 21, TCount = 28;
    const int NCount = VCount * TCount;   // 588
    const int SCount = LCount * NCount;   // 11172

    static bool IsHangulSyllable(char ch)
    {
        int cp = ch;
        return cp >= SBase && cp < SBase + SCount;
    }

    /// Keep only Hangul syllables (optionally spaces), NFC normalize, collapse spaces.
    public static string CleanHangul(string s, bool keepSpaces = true)
    {
        if (string.IsNullOrWhiteSpace(s)) return string.Empty;
        s = s.Normalize(NormalizationForm.FormC);
        var sb = new StringBuilder(s.Length);
        foreach (char ch in s)
        {
            if (IsHangulSyllable(ch) || (keepSpaces && char.IsWhiteSpace(ch)))
                sb.Append(ch);
        }
        var cleaned = sb.ToString();
        return keepSpaces
            ? System.Text.RegularExpressions.Regex.Replace(cleaned, @"\s+", " ").Trim()
            : cleaned.Replace(" ", "");
    }

    /// Decompose syllable to (초성 L, 중성 V, 종성 T). If not Hangul, returns null.
    public static (int L, int V, int T)? Decompose(char ch)
    {
        int code = ch;
        if (code < SBase || code >= SBase + SCount) return null;
        int sIndex = code - SBase;
        int lIndex = sIndex / NCount;
        int vIndex = (sIndex % NCount) / TCount;
        int tIndex = sIndex % TCount; // 0 => no 종성
        int L = LBase + lIndex;
        int V = VBase + vIndex;
        int T = (tIndex == 0) ? 0 : (TBase + tIndex - 1);
        return (L, V, T);
    }

    /// Convert string -> jamo sequence (ints) for edit distance
    static List<int> ToJamoSequence(string s)
    {
        var list = new List<int>(s.Length * 3);
        foreach (char ch in s)
        {
            var d = Decompose(ch);
            if (d is null) continue;
            var (L, V, T) = d.Value;
            list.Add(L);
            list.Add(V);
            if (T != 0) list.Add(T);
        }
        return list;
    }

    // ===== 1) JAMO: Levenshtein (Wagner–Fischer) + NGLD normalization =====

    /// Unit-cost Levenshtein on jamo (insert=delete=substitute=1)
    static int JamoEditDistance(List<int> A, List<int> B)
    {
        int n = A.Count, m = B.Count;
        if (n == 0) return m;
        if (m == 0) return n;

        var dp = new int[n + 1, m + 1];
        for (int i = 0; i <= n; i++) dp[i, 0] = i;
        for (int j = 0; j <= m; j++) dp[0, j] = j;

        for (int i = 1; i <= n; i++)
        {
            for (int j = 1; j <= m; j++)
            {
                int sub = dp[i - 1, j - 1] + (A[i - 1] == B[j - 1] ? 0 : 1);
                int ins = dp[i, j - 1] + 1;
                int del = dp[i - 1, j] + 1;
                dp[i, j] = Math.Min(sub, Math.Min(ins, del));
            }
        }
        return dp[n, m];
    }

    /// Jamo similarity with NGLD normalization (Yujian–Bo): sim = 1 - (2d)/(lenA+lenB+d)
    static double JamoSim_NGLD(string a, string b)
    {
        // remove spaces for jamo DP
        string Atext = CleanHangul(a, keepSpaces: false);
        string Btext = CleanHangul(b, keepSpaces: false);
        var A = ToJamoSequence(Atext);
        var B = ToJamoSequence(Btext);

        int lenA = A.Count, lenB = B.Count;
        if (lenA == 0 && lenB == 0) return 1.0;

        int d = JamoEditDistance(A, B);
        double ngld = (2.0 * d) / (lenA + lenB + d); // c=1 for ins/del
        double sim = 1.0 - ngld;
        if (sim < 0) sim = 0; if (sim > 1) sim = 1;
        return sim;
    }

    // ===== 2) LVT: per-syllable L/V/T partial credit (position-strict) =====
    // Defaults: wL=0.4, wV=0.4, wT=0.2; FULL credit when both T=0 (as you requested).
    static double LVTSimilarity(string a, string b, double wL = 0.4, double wV = 0.4, double wT = 0.2,
                                bool fullCreditWhenBothNoT = true)
    {
        string A = CleanHangul(a, keepSpaces: false);
        string B = CleanHangul(b, keepSpaces: false);
        int n = A.Length, m = B.Length;
        int maxLen = Math.Max(n, m);
        if (maxLen == 0) return 1.0;

        double sum = 0.0;
        int minLen = Math.Min(n, m);
        for (int i = 0; i < minLen; i++)
        {
            var da = Decompose(A[i]);
            var db = Decompose(B[i]);
            if (da is null || db is null) continue;

            var (La, Va, Ta) = da.Value;
            var (Lb, Vb, Tb) = db.Value;

            double s = 0.0;
            if (La == Lb) s += wL;
            if (Va == Vb) s += wV;

            if (Ta == Tb)
            {
                if (Ta == 0)
                    s += (fullCreditWhenBothNoT ? wT : 0.0);   // FULL credit when both open
                else
                    s += wT;                                    // same non-zero coda
            }
            else if ((Ta == 0) ^ (Tb == 0))
            {
                s += 0.5 * wT;                                   // one has T, the other not
            }
            // else: different non-zero codas -> +0

            sum += s;
        }

        // Normalize by max syllable length to be robust to trailing mismatch
        return sum / maxLen;
    }

    // ===== 3) LCS: longest common subsequence over syllables (characters) =====
    static int LCSLen(string a, string b)
    {
        string A = CleanHangul(a, keepSpaces: false);
        string B = CleanHangul(b, keepSpaces: false);
        int n = A.Length, m = B.Length;
        if (n == 0 || m == 0) return 0;

        var dp = new int[n + 1, m + 1];
        for (int i = 1; i <= n; i++)
            for (int j = 1; j <= m; j++)
                dp[i, j] = (A[i - 1] == B[j - 1]) ? dp[i - 1, j - 1] + 1
                                                   : Math.Max(dp[i - 1, j], dp[i, j - 1]);
        return dp[n, m];
    }

    static double LCSSimilarity(string a, string b)
    {
        string A = CleanHangul(a, keepSpaces: false);
        string B = CleanHangul(b, keepSpaces: false);
        int n = A.Length, m = B.Length;
        int maxLen = Math.Max(n, m);
        if (maxLen == 0) return 1.0;
        int lcs = LCSLen(A, B);
        return (double)lcs / maxLen;
    }

    // ===== Final combo: 0.45*Jamo + 0.45*LVT + 0.10*LCS =====
    public static (double Final, bool result) Evaluate(string s1, string s2, float threshold)
    {
        double jamo = JamoSim_NGLD(s1, s2);                     // 0..1
        double lvt = LVTSimilarity(s1, s2, 0.4, 0.4, 0.2, true);
        double lcs = LCSSimilarity(s1, s2);

        double final = 0.45 * jamo + 0.45 * lvt + 0.10 * lcs;
        if (final < 0) final = 0; if (final > 1) final = 1;
        Debug.Log("Speech Recognition: " + s1 + " vs " + s2 + " the final : " + final);

        return (final, final >= threshold);
    }
}
