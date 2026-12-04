using System;

public static class CentralBank
{
    public static string DisplayDenomination(long @base, long multiplier)
    {
        try
        {
            return $"{checked(@base * multiplier)}";
        }
        catch (OverflowException)
        {
            return "*** Too Big ***";
        }
    }

    public static string DisplayGDP(float @base, float multiplier)
    {
       if (@base * multiplier > float.MaxValue / 2)
       {
           return "*** Too Big ***";
       }
        return $"{@base * multiplier}";
    }
    

    public static string DisplayChiefEconomistSalary(decimal salaryBase, decimal multiplier)
    {
         try
        {
            return $"{checked(salaryBase * multiplier)}";
        }
        catch (OverflowException)
        {
            return "*** Much Too Big ***";
        }
    }
}
