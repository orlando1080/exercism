using System.Text;

public static class FoodChain
{

    public static string Recite(int verseNumber)
    {
        string[] animals = { "fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse" };
        string[] reactions =
        {
            "I don't know why she swallowed the fly. Perhaps she'll die.",
            "It wriggled and jiggled and tickled inside her.",
            "How absurd to swallow a bird!",
            "Imagine that, to swallow a cat!",
            "What a hog, to swallow a dog!",
            "Just opened her throat and swallowed a goat!",
            "I don't know how she swallowed a cow!",
            "She's dead, of course!"
        };

        int index = verseNumber - 1;

        if (index < 0 || index >= animals.Length) throw new ArgumentOutOfRangeException();

        StringBuilder sb = new();

        sb.Append($"I know an old lady who swallowed a {animals[index]}.\n");
        sb.Append($"{reactions[index]}\n");

        if (index == animals.Length - 1 || index == 0) return sb.ToString().TrimEnd();

        for (int i = index; i > 0; i--)
        {
            string extension = string.Empty;
            if (animals[i - 1] == "spider") extension = " that wriggled and jiggled and tickled inside her";
            sb.Append($"She swallowed the {animals[i]} to catch the {animals[i - 1]}{extension}.\n");
        }

        sb.Append("I don't know why she swallowed the fly. Perhaps she'll die.");
        return sb.ToString().TrimEnd();
    }

    public static string Recite(int startVerse, int endVerse)
    {
        if (startVerse < 0 || startVerse > 8 || endVerse < 0 || endVerse > 8 || startVerse > endVerse) throw new ArgumentOutOfRangeException();

        StringBuilder sb = new();

        for (int i = startVerse; i <= endVerse; i++)
        {
            sb.Append(Recite(i));

            if (i < endVerse) sb.Append('\n').Append('\n');
        }

        return sb.ToString();
    }
}