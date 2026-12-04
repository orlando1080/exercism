using System;
using System.Collections.Generic;
using System.Text;

public class Robot
{
    private static readonly Random Random = new();
    private static readonly HashSet<string> UsedNames = [];
    public string Name { get; private set; } = CreateNewUniqueName();

    public void Reset() => Name = CreateNewUniqueName();

    private static string CreateNewUniqueName()
    {
        const string letter = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string digits = "0123456789";
        StringBuilder name;

        do
        {
            name = new StringBuilder();
            for (int i = 0; i < 5; i++)
            {
                name.Append(i < 2 ? letter[Random.Next(letter.Length)] : digits[Random.Next(digits.Length)]);
            }

        } while (!UsedNames.Add(name.ToString()));
        return name.ToString();
    }
}