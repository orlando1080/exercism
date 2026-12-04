using System;

public static class Leap
{
    public static bool IsLeapYear(int year)
    {
        if (year % 100 == 0 && year % 400 == 0)
        {
            return true;
        }

        return year % 4 == 0;
    }
}