using System;
using System.Collections.Generic;
using System.Linq;

public static class SumOfMultiples
{
    public static int Sum(IEnumerable<int> multiples, int max) =>
        multiples
            .SelectMany(n => Enumerable.Range(1, n == 0 ? 1 : max / n)
                .Select(i => i * n)
                .TakeWhile(result => result < max))
            .Distinct()
            .Sum();
}