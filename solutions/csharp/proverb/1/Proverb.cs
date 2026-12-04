using System;
using System.Collections.Generic;

using Xunit.Sdk;

public static class Proverb
{
    public static string[] Recite(string[] subjects)
    {
        if (subjects == null || subjects.Length == 0)
        {
            return subjects;
        }

        List<string> prov = [];

        for (int i = 1; i < subjects.Length; i++)
        {
            prov.Add($"For want of a {subjects[i - 1]} the {subjects[i]} was lost.");
        }
        prov.Add($"And all for the want of a {subjects[0]}.");
        return prov.ToArray();
    }
}