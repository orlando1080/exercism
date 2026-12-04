using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class ResistorColorDuo
{
    public static int Value(string[] colors)
    {
        StringBuilder sb = new();

        foreach (string color in colors)
        {
            switch (color)
            {
                case "black":
                    sb.Append((int)Colors.black);
                    break;
                case "brown":
                    sb.Append((int)Colors.brown);
                    break;
                case "red":
                    sb.Append((int)Colors.red);
                    break;
                case "orange":
                    sb.Append((int)Colors.orange);
                    break;
                case "yellow":
                    sb.Append((int)Colors.yellow);
                    break;
                case "green":
                    sb.Append((int)Colors.green);
                    break;
                case "blue":
                    sb.Append((int)Colors.blue);
                    break;
                case "violet":
                    sb.Append((int)Colors.violet);
                    break;
                case "grey":
                    sb.Append((int)Colors.grey);
                    break;
                case "white":
                    sb.Append((int)Colors.white);
                    break;
                default:
                    throw new ArgumentException("Invalid color");
            }
        }
        return int.Parse(sb.ToString()[..2]);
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