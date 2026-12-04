using System.Collections;

public static class MatchingBrackets
{
    private readonly static Dictionary<char, char> _matchingBrackets = new()
    {
        {']', '['},
        {'}', '{'},
        {')', '('},
    };

    private readonly static HashSet<char> _openingBrackets = new(_matchingBrackets.Values);

    public static bool IsPaired(string input)
    {
        Stack<char> symbols = new();

        foreach (char c in input)
        {
            if (_openingBrackets.Contains(c))
                
            {
                symbols.Push(c);
            }
            else if (_matchingBrackets.ContainsKey(c))
            {
                if (symbols.Count == 0) return false;

                if (_matchingBrackets[c] != symbols.Peek()) return false;

                symbols.Pop();
            }
        }
        
        if (symbols.Count != 0) return false;

        return true;
    }
}