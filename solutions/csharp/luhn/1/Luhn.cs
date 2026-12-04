using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class Luhn
{
    public static bool IsValid(string number)
    {
        string parsedNumber = number.Replace(" ", "");
        if (parsedNumber.Length <= 1)
        {
            return false;
        }

        List<int> numbers = [];

        foreach (char c in parsedNumber)
        {
            if (int.TryParse(c.ToString(), out int num))
            {
                numbers.Add(num);
            }
            else
            {
                return false;
            }
        }
        numbers.Reverse();

        return numbers.Select((c, i) => (i + 1) % 2 != 0 ? c : c * 2 <= 9 ? c * 2 : (c * 2) - 9).Sum() % 10 == 0;
    }
}