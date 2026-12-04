using System;
using System.Collections.Generic;
using System.Linq;

public enum Classification
{
    Perfect,
    Abundant,
    Deficient
}

public static class PerfectNumbers
{
    public static Classification Classify(int number)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(number);
        int sum = Enumerable.Range(1, number / 2 + 1).Where(i => number % i == 0 && number != i).Sum();

        return number switch
        {
            _ when sum == number => Classification.Perfect,
            _ when sum > number => Classification.Abundant,
            _ => Classification.Deficient,
        };
    }
}