using System;
using System.Linq;

public class DndCharacter
{
    public int Strength { get; private init; }
    public int Dexterity { get; private init; }
    public int Constitution { get; private init; }
    public int Intelligence { get; private init; }
    public int Wisdom { get; private init; }
    public int Charisma { get; private init; }
    public int Hitpoints { get; private init; }

    public static int Modifier(int score) => (int)Math.Floor((double)(score - 10) / 2);

    public static int Ability() 
    {
        Random random = new Random();
        return Enumerable.Range(1, 4).Select(i => random.Next(1, 7)).OrderDescending().Take(3).Sum();
    }

    public static DndCharacter Generate()
    {
        int constitutionScore = Ability();

        return new DndCharacter
        {
            Strength = Ability(),
            Dexterity = Ability(),
            Constitution = constitutionScore,
            Intelligence = Ability(),
            Wisdom = Ability(),
            Charisma = Ability(),
            Hitpoints = 10 + Modifier(constitutionScore),
        };
    }
}