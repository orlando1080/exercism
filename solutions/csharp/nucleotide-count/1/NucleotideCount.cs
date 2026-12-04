using System;
using System.Collections.Generic;

using Xunit.Sdk;

public static class NucleotideCount
{
    public static IDictionary<char, int> Count(string sequence)
    {
        IDictionary<char, int> count = new Dictionary<char, int>()
        {
            { 'A', 0 },
            { 'C', 0 },
            { 'G', 0 },
            { 'T', 0 },
        };

        foreach (char nucleolide in sequence)
        {
            if (count.TryGetValue(nucleolide, out int num))
            {
                count[nucleolide] += 1;
            }
            else
            {
                throw new ArgumentException();
            }
        }
        return count;
    }
}