using System;

enum AccountType
{
    Guest,
    User,
    Moderator
}

[Flags]
enum Permission : byte
{
    Read = 0b00000001 ,
    Write = 0b00000010,
    None = 0b0001000,
    Delete = 0b0000100 | None,
    All = Read | Write | Delete
}


static class Permissions
{
    public static Permission Default(AccountType accountType)
    {
        if (accountType == AccountType.Guest)
        {
            return Permission.Read;
        }
        if (accountType == AccountType.User)
        {
            return Permission.Read | Permission.Write;
        }
        if (accountType == AccountType.Moderator)
        {
            return Permission.All;
        }
        return Permission.None;
    }

    public static Permission Grant(Permission current, Permission grant)
    {
        if (current == Permission.None)
        {
            return grant;
        }
        Permission newPermission = current | grant;
        return newPermission;
    }

    public static Permission Revoke(Permission current, Permission revoke)
    {
        if (current == revoke || revoke == Permission.All)
        {
            return Permission.None;
        }
        Permission newPermission = current | revoke;
        newPermission = newPermission & ~revoke;
        
        return newPermission;
    }

    public static bool Check(Permission current, Permission check)
    {
        return current.HasFlag(check);
    }
}
