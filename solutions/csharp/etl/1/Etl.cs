using System;
using System.Collections.Generic;

public static class Etl
{
    public static Dictionary<string, int> Transform(Dictionary<int, string[]> old)
    {
        Dictionary<string, int> result = new();

        foreach (KeyValuePair<int, string[]> pair in old)
        {
            foreach (string c in pair.Value)
            {
                result[c.ToLower()] = pair.Key;
            }
        }

        return result;
    }
}