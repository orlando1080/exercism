using System;
using System.Linq;

public static class IsbnVerifier
{
    public static bool IsValid(string number)
    {
        string parsedIsbn = number.Replace("-", "");
        if (parsedIsbn.Length != 10 || !parsedIsbn[..8].All(char.IsDigit))
        {
            return false;
        }

        if (parsedIsbn.EndsWith('X'))
        {
            return (Enumerable.Range(0, 9).Reverse().Select(n => (int.Parse(parsedIsbn[..9][8 - n].ToString()) * (n + 2))).Sum() + 10) % 11 == 0;
        }

        if (char.IsDigit(parsedIsbn[^1]))
        {
            return Enumerable.Range(0, 10).Reverse().Select(n => (int.Parse(parsedIsbn[9 - n].ToString()) * (n + 1))).Sum() % 11 == 0;

        }
        return false;
    }
}