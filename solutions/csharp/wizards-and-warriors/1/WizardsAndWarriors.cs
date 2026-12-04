using System;

abstract class Character
{
    protected string _characterType;
    
    public Character(string characterType)
    {
        this._characterType = characterType;
    }

    public abstract int DamagePoints(Character target);

    public virtual bool Vulnerable() => false;
   
    public virtual string ToString() => $"Character is a {_characterType}";
 
}

class Warrior : Character
{
    public Warrior() : base("ehllo")
    {
    }

    public override string ToString() => $"Character is a Warrior";

    public override int DamagePoints(Character target)
    {
        if (target.Vulnerable())
        {
            return 10;
        }
        return 6;
    }
}

class Wizard : Character
{
    private bool _isVulnerable = true;

    public Wizard() : base("TODO")
    {
    }

    public override string ToString() => $"Character is a Wizard";

    public override int DamagePoints(Character target)
    {
        if (_isVulnerable)
        {
            return 3;
        }
        return 12;
    }

    public override bool Vulnerable() => _isVulnerable;

    public void PrepareSpell()
    {
        _isVulnerable = false;
    }
}
