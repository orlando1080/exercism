using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class ParallelLetterFrequency
{
    public static Dictionary<char, int> Calculate(IEnumerable<string> texts)
    {
        StringBuilder sb = new ();
        foreach (var text in texts)
        {
            foreach (var c in text.Where(char.IsLetter))
            {
                sb.Append(c);
            }
        }
        return sb != null ? sb.ToString().ToLower().GroupBy(c => c).ToDictionary(c => c.Key, c => c.Count()) : new Dictionary<char, int>();
    }
}