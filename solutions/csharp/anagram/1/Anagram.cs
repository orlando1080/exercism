using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Runtime.InteropServices.Marshalling;

public class Anagram
{
    private readonly string _sortedBaseword;
    private readonly string _originalBaseword;
    public Anagram(string baseWord)
    {
        _originalBaseword = baseWord.ToLower();
        char[] baseWordArray = baseWord.ToLower().ToCharArray();
        Array.Sort(baseWordArray);
        _sortedBaseword = new string(baseWordArray);
    }

    public string[] FindAnagrams(string[] potentialMatches)
    {
        List<string> matches = [];
        foreach (var anagram in potentialMatches)
        {
            char[] anagramArray = anagram.ToLower().ToCharArray();
            Array.Sort(anagramArray);
            string organisedAnagram = new string(anagramArray);
            if (organisedAnagram == _sortedBaseword && !_originalBaseword.Equals(anagram, StringComparison.CurrentCultureIgnoreCase))
            {
                matches.Add(anagram);
            }
        }
        return matches.ToArray();
    }
}