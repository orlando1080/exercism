
public static class BottleSong
{
    public static string[] Recite(int startBottles, int takeDown)
    {
        string[] numbers = { "One",  "Two", "Three", "Four", "Five",  "Six", "Seven", "Eight", "Nine", "Ten" };
        List<string> recites = [];

        for (int i = startBottles; i > startBottles - takeDown; i--)
        {
            recites.Add($"{numbers[i - 1]} green {(i == 1 ? "bottle" : "bottles")} hanging on the wall,");
            recites.Add($"{numbers[i - 1]} green {(i == 1 ? "bottle" : "bottles")} hanging on the wall,");
            recites.Add("And if one green bottle should accidentally fall,");
            recites.Add($"There'll be {(i == 1 ? "no" : numbers[i - 2].ToLower())} green {(i  == 2 ? "bottle" : "bottles")} hanging on the wall.");
            if (i - 1 > startBottles - takeDown)
            {
                recites.Add("");
            }
        }
        return recites.ToArray();
    }
}