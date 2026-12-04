using System;
using System.Text;

public static class RnaTranscription
{
    public static string ToRna(string strand)
    {
        StringBuilder rna = new StringBuilder();

        foreach (char letter in strand)
        {
            switch (letter)
            {
                case 'A':
                    rna.Append('U');
                    break;
                case 'C':
                    rna.Append('G');
                    break;
                case 'G':
                    rna.Append('C');
                    break;
                case 'T':
                    rna.Append('A');
                    break;
            }
        }
        return rna.ToString();
    }
}