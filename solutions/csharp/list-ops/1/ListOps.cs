using System;
using System.Collections.Generic;
using System.Linq;

public static class ListOps
{
    public static int Length<T>(List<T> input)
    {
        return input.Count;
    }

    public static List<T> Reverse<T>(List<T> input) => input.AsEnumerable().Reverse().ToList();

    public static List<TOut> Map<TIn, TOut>(List<TIn> input, Func<TIn, TOut> map) => input.Select(map).ToList();

    public static List<T> Filter<T>(List<T> input, Func<T, bool> predicate) => input.Where(predicate).ToList();

    public static TOut Foldl<TIn, TOut>(List<TIn> input, TOut start, Func<TOut, TIn, TOut> func) => input.Aggregate(start, func);

    public static TOut Foldr<TIn, TOut>(List<TIn> input, TOut start, Func<TIn, TOut, TOut> func)
    {
        TOut accumulator = start;
        for (int i = input.Count - 1; i >= 0; i--)
        {
            accumulator = func(input[i], accumulator);
        }
        return accumulator;
    }

    public static List<T> Concat<T>(List<List<T>> input) => input.SelectMany(x => x).ToList();


    public static List<T> Append<T>(List<T> left, List<T> right) => left.Concat(right).ToList();

}