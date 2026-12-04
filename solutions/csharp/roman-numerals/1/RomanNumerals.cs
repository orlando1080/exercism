using System.Text;

public static class RomanNumeralExtension
{
    public static string ToRoman(this int value)
    {
        string[] romanNumerals = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };
        int[] values = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };

        StringBuilder romanNumeral = new();

        int i = 0;

        while (value > 0)
        {
            foreach (int _ in Enumerable.Range(0, value / values[i]))
            {
                Console.WriteLine(value / values[i]);
                romanNumeral.Append(romanNumerals[i]);
                value -= values[i];
            }

            i++;
        }

        return romanNumeral.ToString();
    }
}