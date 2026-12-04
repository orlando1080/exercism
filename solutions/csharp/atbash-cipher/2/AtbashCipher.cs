using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public static class AtbashCipher
{
    private static readonly Dictionary<char, char> Translation = new()
    {
        { 'a', 'z' },
        { 'b', 'y' },
        { 'c', 'x' },
        { 'd', 'w' },
        { 'e', 'v' },
        { 'f', 'u' },
        { 'g', 't' },
        { 'h', 's' },
        { 'i', 'r' },
        { 'j', 'q' },
        { 'k', 'p' },
        { 'l', 'o' },
        { 'm', 'n' },
        { 'n', 'm' },
        { 'o', 'l' },
        { 'p', 'k' },
        { 'q', 'j' },
        { 'r', 'i' },
        { 's', 'h' },
        { 't', 'g' },
        { 'u', 'f' },
        { 'v', 'e' },
        { 'w', 'd' },
        { 'x', 'c' },
        { 'y', 'b' },
        { 'z', 'a' }
    };
    public static string Encode(string plainValue)
    {

        StringBuilder encodedString = new();
        StringBuilder parsedPlainValue = new();
        int count = 0;

        foreach (var c in plainValue.ToLower().Where(char.IsLetterOrDigit))
        {
            parsedPlainValue.Append(c);
        }

        foreach (char key in parsedPlainValue.ToString())
        {
            encodedString.Append(Translation.GetValueOrDefault(key, key));
            count++;
            if (count % 5 == 0)
            {
                encodedString.Append(' ');
            }
        }
        return encodedString.ToString().TrimEnd();
    }

    public static string Decode(string encodedValue)
    {
        StringBuilder decodedString = new();
        StringBuilder parsedEncodedValue = new();

        foreach (char c in encodedValue.ToLower().Where(c => !char.IsWhiteSpace(c)))
        {
            parsedEncodedValue.Append(c);
        }


        foreach (char key in parsedEncodedValue.ToString())
        {
            decodedString.Append(Translation.GetValueOrDefault(key, key));
        }
        return decodedString.ToString();
    }
}