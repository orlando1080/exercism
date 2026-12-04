using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class WordCount
{
    public static IDictionary<string, int> CountWords(string phrase)
    {
        string parsedString = Regex.Replace(phrase.ToLower(), @"(?<!\w)'|'(?!\w)|[^\w\s']", " ").Trim();
        Dictionary<string, int> wordCount = Regex.Split(parsedString, @"\s+").GroupBy(word => word).ToDictionary(group => group.Key, group => group.Count());
        return wordCount;
    }
}