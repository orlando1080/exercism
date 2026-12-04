using System;

public static class SquareRoot
{
    public static int Root(int number)
    {
        return BabylonianSqrt(number);
    }

    private static int BabylonianSqrt(int number, double tolerance = 0.0001)
    {
        if (number < 0)
        {
            throw new Exception("Cannot calculate square root of a negative number.");
        }
        
        int guess = number;  // Initial guess
        int next_guess = 1;  // Another initial value

        while (Math.Abs(guess - next_guess) > tolerance)
        {
            guess = next_guess;
            next_guess = (guess + number / guess) / 2;  // Babylonian method
        }

        return next_guess;
    }
}
