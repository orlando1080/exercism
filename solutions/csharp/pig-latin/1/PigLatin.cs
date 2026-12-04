using System;
using System.Text;
using System.Text.RegularExpressions;

public static class PigLatin
{
    public static string Translate(string word)
    {
        StringBuilder sb = new();
        string vowelPattern = @"\b([aeiou]|xr|yt)";
        string constantPattern = @"\b[^aeiou]*qu|\b[^aeiou]+(?=y)|\b[^aeiou]+";

        Regex vowelsMatch = new Regex(vowelPattern, RegexOptions.IgnoreCase);

        foreach (string w in word.Split(" "))
        {
            if (vowelsMatch.IsMatch(w))
            {
                sb.Append(w);
            }
            else
            {
                Match match = Regex.Match(w, constantPattern, RegexOptions.IgnoreCase); // Find the match
                if (match.Success)
                {
                    string modifiedWord = string.Concat(w.AsSpan(match.Value.Length), match.Value);
                    sb.Append(modifiedWord);
                }
            }
            sb.Append("ay ");
        }
        return sb.ToString().Trim();
    }
}