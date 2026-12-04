using System;
using System.Diagnostics.Metrics;
using System.Linq;

public enum YachtCategory
{
    Ones = 1,
    Twos = 2,
    Threes = 3,
    Fours = 4,
    Fives = 5,
    Sixes = 6,
    FullHouse = 7,
    FourOfAKind = 8,
    LittleStraight = 9,
    BigStraight = 10,
    Choice = 11,
    Yacht = 12,
}

public static class YachtGame
{
    public static int Score(int[] dice, YachtCategory category)
    {
        if (dice.Distinct().Count() == 1 && category == YachtCategory.Yacht) return 50;

        if (dice.Any(c => c == 1) && category == YachtCategory.Ones) return dice.Count(c => c == 1);

        if (dice.Any(c => c == 2) && category == YachtCategory.Twos) return dice.Count(c => c == 2) * 2;

        if (dice.Any(c => c == 3) && category == YachtCategory.Threes) return dice.Count(c => c == 3) * 3;

        if (dice.Any(c => c == 4) && category == YachtCategory.Fours) return dice.Count(c => c == 4) * 4;

        if (dice.Any(c => c == 5) && category == YachtCategory.Fives) return dice.Count(c => c == 5) * 5;

        if (dice.Any(c => c == 6) && category == YachtCategory.Sixes) return dice.Count(c => c == 6) * 6;

        if (dice.Distinct().Count() == 2 && dice.GroupBy(n => n).Any(g => g.Count() == 3) && category == YachtCategory.FullHouse) return dice.Sum();

        if ((dice.Distinct().Count() == 2 || dice.Distinct().Count() == 1)  && dice.GroupBy(n => n).Any(g => g.Count() >= 4) && category == YachtCategory.FourOfAKind) return dice.GroupBy(n => n).First(g => g.Count() >= 4).Key * 4;

        if (dice.Sum() == 15 && category == YachtCategory.LittleStraight || dice.Sum() == 20 && category == YachtCategory.BigStraight) return 30;

        return category == YachtCategory.Choice ? dice.Sum() : 0;
    }
}