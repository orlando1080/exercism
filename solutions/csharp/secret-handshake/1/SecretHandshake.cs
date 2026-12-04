using System;
using System.Collections.Generic;

public static class SecretHandshake
{
    public static string[] Commands(int commandValue)
    {
        List<string> commands = [];

        if (commandValue.HasFlagFast(CommandType.Wink))
        {
            commands.Add("wink");
        }

        if (commandValue.HasFlagFast(CommandType.DoubleBlink))
        {
            commands.Add("double blink");
        }

        if (commandValue.HasFlagFast(CommandType.CloseEyes))
        {
            commands.Add("close your eyes");
        }

        if (commandValue.HasFlagFast(CommandType.Jump))
        {
            commands.Add("jump");
        }

        if (commandValue.HasFlagFast(CommandType.Reverse))
        {
            commands.Reverse();
        }

        return commands.ToArray();
    }
}

[Flags]
public enum CommandType
{
    Wink = 1,
    DoubleBlink = 2,
    CloseEyes = 4,
    Jump = 8,
    Reverse = 16
}

public static class CommandTypeExtensions
{
    public static bool HasFlagFast(this int value, CommandType flag) => (value & (int)flag) != 0;
}