using System;
using System.Text;

public static class ResistorColorTrio
{
    public static string Label(string[] colors)
    {
        // Input validation (check for null, empty array, invalid length)
        if (colors is not { Length: 3 })
        {
            throw new ArgumentException("Invalid input: colors array must contain three elements.");
        }

        int[] values = new int[3]; // Array to store numerical color values

        // Convert colors to numerical values
        for (int i = 0; i < 3; i++)
        {
            string color = colors[i].ToLower(); // Case-insensitive comparison

            if (!Enum.TryParse(color, out Colors enumValue))
            {
                throw new ArgumentException($"Invalid color: {colors[i]}");
            }
            values[i] = (int)enumValue;
        }

        // Calculate resistance and unit
        if (values[1] == (int)Colors.black && values[2] == (int)Colors.red)
        {
            return $"{values[0]} kiloohms";
        }

        return values[2] switch
        {
            (int)Colors.black => $"{values[0]}{values[1]} ohms",
            (int)Colors.brown => $"{values[0]}{values[1]}0 ohms",
            (int)Colors.red => $"{values[0]}{values[1]}00 ohms",
            (int)Colors.orange => $"{values[0]}{values[1]} kiloohms",
            _ => $"{values[0]}{values[1]}0 kiloohms"
        };
    }
}

public enum Colors
{
    black,
    brown,
    red,
    orange,
    yellow,
    green,
    blue,
    violet,
    grey,
    white,
}