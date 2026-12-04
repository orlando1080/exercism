using System;
using System.Collections.Generic;
using System.Linq;

public static class Acronym
{
    public static string Abbreviate(string phrase)
    {
        string[] words = phrase.Split(new char[] {' ', '.', '?', '!', '_', '-'}, StringSplitOptions.RemoveEmptyEntries);

        return string.Concat(words.Select(word => word[0])).ToUpper();
    }
}