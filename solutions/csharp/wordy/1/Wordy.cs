using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class Wordy
{
    public static int Answer(string question)
    {
        string pattern = @"^What is (-?\d+)((?:\s+(plus|minus|multiplied by|divided by)\s+(-?\d+))*)\?$";
        Regex regex = new Regex(pattern, RegexOptions.IgnoreCase);

        if (!regex.IsMatch(question))
        {
            throw new ArgumentException("Invalid question format.");
        }

        Match match = regex.Match(question);

        // The first number is always in Group 1
        int result = int.Parse(match.Groups[1].Value);

        // Group 2 contains all operator-number pairs as a single string (not directly useful here)
        // Groups 3 and 4 capture the operator and number respectively in each match of the repeated group

        for (int i = 0; i < match.Groups[3].Captures.Count; i++)
        {
            string op = match.Groups[3].Captures[i].Value; // Operator
            int number = int.Parse(match.Groups[4].Captures[i].Value); // Corresponding number

            result = op switch
            {
                "plus" => result + number,
                "minus" => result - number,
                "multiplied by" => result * number,
                "divided by" => result / number,
                _ => throw new InvalidOperationException("Unexpected operator.")
            };
        }

        return result;
    }
}