using System;
using System.Collections.Generic;
using System.Text;

public static class ProteinTranslation
{
    public static string[] Proteins(string strand)
    {
        List<string> codons = [];
        List<string> proteins = [];
        int count = 0;

        while (count < strand.Length)
        {
            codons.Add(strand.Substring(0 + count, 3));
            count += 3;
        }

        foreach (string codon in codons)
        {
            switch (codon)
            {
                case "AUG":
                    proteins.Add("Methionine");
                    break;

                case "UUU":
                case "UUC":
                    proteins.Add("Phenylalanine");
                    break;

                case "UUA":
                case "UUG":
                    proteins.Add("Leucine");
                    break;

                case "UCU":
                case "UCC":
                case "UCG":
                case "UCA":
                    proteins.Add("Serine");
                    break;

                case "UAU":
                case "UAC":
                    proteins.Add("Tyrosine");
                    break;

                case "UGU":
                case "UGC":
                    proteins.Add("Cysteine");
                    break;

                case "UGG":
                    proteins.Add("Tryptophan");
                    break;

                    case "UAA":
                    case "UAG":
                    case "UGA":
                        goto breakOut;
            }
        }

        breakOut:
            return proteins.ToArray();
    }
}