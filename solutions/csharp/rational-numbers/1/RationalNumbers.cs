using System;
using System.Diagnostics;

internal static class RealNumberExtension
{
    public static double Expreal(this int realNumber, RationalNumber r) => r.Expreal(realNumber);
}

internal readonly struct RationalNumber
{
    private readonly int _numerator;
    private readonly int _denominator;
    public RationalNumber(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new ArgumentException("Denominator cannot be zero.");
        }

        _numerator = numerator;
        _denominator = denominator;
    }

    public static RationalNumber operator +(RationalNumber r1, RationalNumber r2) => new RationalNumber(r1._numerator * r2._denominator + r1._denominator * r2._numerator, r1._denominator * r2._denominator).Reduce();

    public static RationalNumber operator -(RationalNumber r1, RationalNumber r2) => new RationalNumber(r1._numerator * r2._denominator - r1._denominator * r2._numerator, r1._denominator * r2._denominator).Reduce();

    public static RationalNumber operator *(RationalNumber r1, RationalNumber r2) => new RationalNumber(r1._numerator * r2._numerator, r1._denominator * r2._denominator).Reduce();

    public static RationalNumber operator /(RationalNumber r1, RationalNumber r2) => new RationalNumber(r1._numerator * r2._denominator, r2._numerator * r1._denominator).Reduce();

    public RationalNumber Abs() => new RationalNumber(Math.Abs(_numerator), Math.Abs(_denominator)).Reduce();

    public RationalNumber Exprational(int power)
    {
        if (power == 0)
        {
            return new RationalNumber(1, 1);
        }

        // Calculate if the result should be negative
        bool shouldBeNegative = _numerator < 0 && power % 2 != 0;

        int numerator = (int)Math.Pow(Math.Abs(_numerator), Math.Abs(power));
        int denominator = (int)Math.Pow(Math.Abs(_denominator), Math.Abs(power));

        if (power < 0)
        {
            (numerator, denominator) = (denominator, numerator);
        }

        // Apply the sign after all calculations
        if (shouldBeNegative)
        {
            numerator *= -1;
        }
        return new RationalNumber(numerator, denominator).Reduce();
    }

    public RationalNumber Reduce()
    {
        int a = _numerator;
        int b = _denominator;
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = Math.Abs(temp);
        }
        return _denominator < 0 ? new RationalNumber(_numerator / a * -1, _denominator / a * -1) : new RationalNumber(_numerator / a, _denominator / a);
    }

    public double Expreal(int baseNumber)
    {
        double power = Math.Pow(Math.Abs(baseNumber), Math.Abs(_numerator));
        double denominatorRoot = Math.Pow(power, 1.0 / _denominator);

        if (_numerator < 0)
        {
            return 1.0 / denominatorRoot;
        }
        return denominatorRoot;
    }
}