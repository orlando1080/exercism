using System;
using System.Text;

public static class BeerSong
{
    public static string Recite(int startBottles, int takeDown)
    {
        StringBuilder sb = new();

        for (int i = 1; i <= takeDown; i++)
        {
            switch (startBottles)
            {
                case > 1:
                    sb.Append($"{startBottles} bottles of beer on the wall, {startBottles} bottles of beer.\n");
                    sb.Append($"Take one down and pass it around, {(startBottles > 2 ? startBottles - 1 + " bottles" : startBottles - 1 + " bottle")} of beer on the wall.");
                    break;
                case 1:
                    sb.Append($"{startBottles} bottle of beer on the wall, {startBottles} bottle of beer.\n");
                    sb.Append("Take it down and pass it around, no more bottles of beer on the wall.");
                    break;
                case 0:
                    sb.Append($"No more bottles of beer on the wall, no more bottles of beer.\n");
                    sb.Append($"Go to the store and buy some more, 99 bottles of beer on the wall.");
                    break;
            }

            if (takeDown == i)
            {
                continue;
            }

            sb.Append("\n\n");
            startBottles--;
        }
        return sb.ToString();
    }
}