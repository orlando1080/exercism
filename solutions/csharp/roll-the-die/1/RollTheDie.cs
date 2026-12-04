using System;

public class Player
{
    public int RollDie()
    {
        Random rollDie = new Random();
        return rollDie.Next(1, 19);
    }

    public double GenerateSpellStrength()
    {
        Random spellStrength = new Random();
        return spellStrength.NextDouble();    
    }
}
