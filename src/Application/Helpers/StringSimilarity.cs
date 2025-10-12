namespace AITools.Application.Helpers;

public static class StringSimilarity
{
    /// <summary>
    /// Calculate similarity between two strings using Levenshtein distance
    /// </summary>
    /// <param name="name1">First string</param>
    /// <param name="name2">Second string</param>
    /// <returns>Similarity score between 0.0 and 1.0 (1.0 = identical)</returns>
    public static double CalculateNameSimilarity(string name1, string name2)
    {
        if (string.IsNullOrEmpty(name1) && string.IsNullOrEmpty(name2))
            return 1.0;

        if (string.IsNullOrEmpty(name1) || string.IsNullOrEmpty(name2))
            return 0.0;

        var distance = ComputeLevenshteinDistance(name1.ToLower(), name2.ToLower());
        var maxLength = Math.Max(name1.Length, name2.Length);

        return 1.0 - (double)distance / maxLength;
    }

    /// <summary>
    /// Compute the Levenshtein distance between two strings
    /// </summary>
    private static int ComputeLevenshteinDistance(string s, string t)
    {
        var d = new int[s.Length + 1, t.Length + 1];

        for (int i = 0; i <= s.Length; i++)
            d[i, 0] = i;

        for (int j = 0; j <= t.Length; j++)
            d[0, j] = j;

        for (int i = 1; i <= s.Length; i++)
        {
            for (int j = 1; j <= t.Length; j++)
            {
                int cost = (t[j - 1] == s[i - 1]) ? 0 : 1;
                d[i, j] = Math.Min(
                    Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                    d[i - 1, j - 1] + cost);
            }
        }

        return d[s.Length, t.Length];
    }
}