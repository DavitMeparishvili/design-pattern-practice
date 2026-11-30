using System.Text;

namespace MyApp.Examples;

/// <summary>
/// The original exercises from the first version of Program.cs, preserved as-is.
/// They live here so the menu can reach them and the compiler sees them used.
/// </summary>
public static class StringExercises
{
    public static void Run()
    {
        Console.WriteLine($"GcdOfStrings(\"ABCABC\", \"ABC\") = \"{GcdOfStrings("ABCABC", "ABC")}\"");
        Console.WriteLine($"MergeAlternately(\"abc\", \"xyz\") = \"{MergeAlternately("abc", "xyz")}\"");
    }

    public static string MergeAlternately(string word1, string word2)
    {
        var largestWord = word1.Length >= word2.Length ? word1.Length : word2.Length;

        var result = new StringBuilder();

        for (int i = 0; i < largestWord; i++)
        {
            if (i <= word1.Length - 1)
            {
                result.Append(word1[i]);
            }

            if (i <= word2.Length - 1)
            {
                result.Append(word2[i]);
            }
        }

        return result.ToString();
    }

    public static string GcdOfStrings(string str1, string str2)
    {
        var shorterCandidate = str1.Length <= str2.Length ? str1 : str2;

        if (str1.Length % shorterCandidate.Length != 0 || str2.Length % shorterCandidate.Length != 0)
        {
            return "";
        }

        var devideResult1 = str1.Length / shorterCandidate.Length;

        var candidate1 = new StringBuilder();

        for (int i = 0; i < devideResult1; i++)
        {
            candidate1.Append(shorterCandidate);
        }

        if (!string.Equals(str1, candidate1.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            return "";
        }

        var devideResult2 = str2.Length / shorterCandidate.Length;

        string substring2 = string.Concat(shorterCandidate);
        var candidate2 = new StringBuilder();

        for (int i = 0; i < devideResult2; i++)
        {
            candidate2.Append(substring2);
        }

        if (!string.Equals(str2, candidate2.ToString(), StringComparison.OrdinalIgnoreCase))
        {
            return "";
        }

        return shorterCandidate;
    }
}
