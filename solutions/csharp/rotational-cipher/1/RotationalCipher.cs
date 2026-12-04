using System;

public static class RotationalCipher
{
    public static string Rotate(string text, int shiftKey)
    {
        string cipher = "";
        foreach (char chr in text)
        {
            if (Char.IsWhiteSpace(chr) || Char.IsNumber(chr) || Char.IsPunctuation(chr))
            {
                cipher += chr;
                
            }
            else if (Char.IsUpper(chr)) 
            {
                cipher += Convert.ToChar(((int)chr + shiftKey - 65) % 26 + 65);
            }
            else
            {
                cipher += Convert.ToChar(((int)chr + shiftKey - 97) % 26 + 97);
            }
        }
        return cipher;
    }
}