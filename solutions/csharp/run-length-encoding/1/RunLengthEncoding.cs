using System;
using System.Text;

public static class RunLengthEncoding
{
    public static string Encode(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        int count = 0;
        char currentChar = input[0];
        StringBuilder encoded = new();
        foreach (var c in input)
        {
            if (c != currentChar)
            {
                if (count > 1)
                {
                    encoded.Append(count).Append(currentChar);
                }
                else
                {
                    encoded.Append(currentChar);
                }
                currentChar = c;
                count = 0;
            }
            count++;
        }
        if (count > 1)
        {
            encoded.Append(count).Append(currentChar);
        }
        else
        {
            encoded.Append(currentChar);
        }
        return encoded.ToString();
    }

    public static string Decode(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        StringBuilder digit = new();
        StringBuilder decoded = new();

        foreach (char c in input)
        {
            if (char.IsDigit(c))
            {
                digit.Append(c);
            }
            else
            {
                if (digit.Length == 0)
                {
                    decoded.Append(c);
                }
                else
                {
                    int count = int.Parse(digit.ToString());
                    digit.Clear();
                    for (int i = 0; i < count; i++)
                    {
                        decoded.Append(c);
                    }
                }
            }
        }
        return decoded.ToString();
    }
}