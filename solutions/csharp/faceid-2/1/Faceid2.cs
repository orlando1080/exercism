using System;

public class FacialFeatures
{
    public string EyeColor { get; }
    public decimal PhiltrumWidth { get; }

    public FacialFeatures(string eyeColor, decimal philtrumWidth)
    {
        EyeColor = eyeColor;
        PhiltrumWidth = philtrumWidth;
    }

    public override int GetHashCode()
    {
        return EyeColor.GetHashCode() ^ PhiltrumWidth.GetHashCode();
    }
}

public class Identity
{
    public string Email { get; }
    public FacialFeatures FacialFeatures { get; }

    public Identity(string email, FacialFeatures facialFeatures)
    {
        Email = email;
        FacialFeatures = facialFeatures;
    }

    public override int GetHashCode()
    {
        return Email.GetHashCode() ^ FacialFeatures.GetHashCode();
    }
}

public class Authenticator
{
    public Identity Identity { get; set; }
    
    public static bool AreSameFace(FacialFeatures faceA, FacialFeatures faceB) => faceA.GetHashCode() == faceB.GetHashCode();
    

    public bool IsAdmin(Identity identity) => identity.GetHashCode() == new Identity("admin@exerc.ism", new FacialFeatures("green", 0.9m)).GetHashCode();

    public bool Register(Identity identity)
    {
        if (Identity == null)
        {
            Identity = identity;
            return true;
        }
        if (Identity.GetHashCode() != identity.GetHashCode())
        {
            Identity = identity;
            return true;
        }
        return false;
        
    }

    public bool IsRegistered(Identity identity) => identity.GetHashCode() == Identity.GetHashCode();

    public static bool AreSameObject(Identity identityA, Identity identityB) => identityA.Equals(identityB);
}
