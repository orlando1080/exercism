using System;
using System.Linq;
using System.Text.RegularExpressions;

public static class Pangram
{
    public static bool IsPangram(string input)
    {
        const string alphabet = "abcdefghijklmnopqrstuvwxyz";
        return alphabet.All(input.ToLower().Contains);
    }
}