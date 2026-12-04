using System;

public static class Grains
{
    public static ulong Square(int n)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(n, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(n, 64);
        return (ulong)Math.Pow(2, n - 1);
    }

    public static ulong Total()
    {
        ulong sum = 0;
        for (int i = 1; i <= 64; i++)
        {
            sum += Square(i);
        }
        return sum;
    }
}