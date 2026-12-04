using System;
using System.Collections.Generic;
using System.Linq;

public static class ArmstrongNumbers
{
    public static bool IsArmstrongNumber(int number)
    {
        List<char> stringNum = number.ToString().ToList();
        
        return number == stringNum.Select(n => Math.Pow(char.GetNumericValue(n), stringNum.Count)).Sum();
    }
}