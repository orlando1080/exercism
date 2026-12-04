using System;
using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        StringBuilder newIdentifier = new StringBuilder();

        for (int i = 0; i < identifier.Length; i++)
        {
            if (Char.IsWhiteSpace(identifier[i]))
            {
                newIdentifier.Append('_');
            }
            else if (identifier[i] == '-')
            {
                newIdentifier.Append("");
                i++;
                newIdentifier.Append(identifier[i].ToString().ToUpper());
            }
            else if (Char.IsControl(identifier[i]))
            {
                newIdentifier.Append("CTRL");
            }
            else if (!Char.IsLetter(identifier[i]))
            {
                newIdentifier.Append("");
            }
            else if (Char.IsBetween(identifier[i], 'α', 'ω'))
            {
                newIdentifier.Append("");
            }
            else
            {
                newIdentifier.Append(identifier[i]);
            }
        }
        return newIdentifier.ToString();
    }
}
