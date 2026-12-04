using System;
using System.Linq;

public static class Bob
{
    public static string Response(string statement)
    {
        if (string.IsNullOrWhiteSpace(statement))
        {
            return "Fine. Be that way!";
        }

        var filteredStatement = statement.Where(c => (!char.IsPunctuation(c) && !char.IsWhiteSpace(c)) || c == '?');
        var normalisedString = new string(filteredStatement.ToArray());

        if (normalisedString.EndsWith('?'))
        {
            string questionBody = normalisedString[..^1];
            if (!string.IsNullOrWhiteSpace(questionBody) &&
                questionBody.Any(char.IsLetter) &&
                questionBody.All(char.IsUpper))
            {
                return "Calm down, I know what I'm doing!";
            }

            return "Sure.";
        }

        if (normalisedString.Any(char.IsLetter) && normalisedString.All(c => char.IsUpper(c) || !char.IsLetter(c)))
        {
            return "Whoa, chill out!";
        }

        return "Whatever.";
    }
}