using System;
using System.Linq;

public static class Isogram
{
    public static bool IsIsogram(string word)
    {
        string normalisedWord = word.ToUpper().Replace(" ", "").Replace("-", "");

        return normalisedWord.All(character => normalisedWord.Count(character) <= 1);
    }

    private static int Count(this string str, char character) => str.Count(c => c == character);
}