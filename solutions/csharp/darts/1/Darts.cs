using System;

public static class Darts
{
    public static int Score(double x, double y)
    {
        double distance = Math.Abs(x) + Math.Abs(y);

        return distance switch
        {
            <= 1.5 => 10,
            <= 7 => 5,
            <= 14 => 1,
            _ => 0
        };
    }
}