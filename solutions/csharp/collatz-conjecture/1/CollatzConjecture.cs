using System;

public static class CollatzConjecture
{
    public static int Steps(int number)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(number);

        if (number == 1)
        {
            return 0;
        }

        return 1 + ((number % 2 == 0) ? Steps(number / 2) : Steps(number * 3 + 1));
    }
}