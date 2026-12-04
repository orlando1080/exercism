using System;

static class AssemblyLine
{
    public static double SuccessRate(int speed)
    {
        if (speed >= 1 && speed <= 4)
        {
            return 1;
        }
        if (speed > 4 && speed <= 8)
        {
            return 0.9;
        }
        if (speed == 9)
        {
            return 0.8;
        }
        if (speed == 10)
        {
            return 0.77;
        }
        return 0;
    }
    
    public static double ProductionRatePerHour(int speed) => speed * 221 * AssemblyLine.SuccessRate(speed);

    public static int WorkingItemsPerMinute(int speed) => (int)(speed * 221 * AssemblyLine.SuccessRate(speed) / 60);
}
