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
    Read = 0b00000001,
    Write = 0b00000010,
    Delete = 0b00000100 | None, // Only the Delete flag
    All = Read | Write | Delete, // All permissions without None
    None = 0b00010000  // Represents no permissions (can be omitted if not explicitly needed)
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
        return current | grant;
    }

    public static Permission Revoke(Permission current, Permission revoke)
    {
        if (current == revoke || revoke == Permission.All)
        {
            return Permission.None;
        }      
        return current & ~revoke;
    }

    public static bool Check(Permission current, Permission check) => current.HasFlag(check);
}
