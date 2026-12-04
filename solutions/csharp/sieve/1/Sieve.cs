using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading;

public static class Sieve
{
    public static int[] Primes(int limit)
    {
        List<int> primes = [];

        ArgumentOutOfRangeException.ThrowIfLessThan(limit, 1);

        for (int number = 2; number <= limit; number++)
        {
            bool isPrime = true;
            for (int i = 2; i < number; i++)
            {
                int temp = number;
                while (temp > 0)
                {
                    temp -= i;
                    if (temp != 0)
                    {
                        continue;
                    }

                    isPrime = false;
                    break;
                }
                if (!isPrime)
                {
                    break;
                }
            }
            if (isPrime)
            {
                primes.Add(number);
            }
        }

        return primes.ToArray();
    }
}