using System;
using System.Text.RegularExpressions;

static class LogLine
{
    public static string Message(string logLine)
    {
        MatchCollection matches = Regex.Matches(logLine, @"(?<=:\s).+");
        return matches[0].ToString().Trim();
    }

    public static string LogLevel(string logLine)
    {
        MatchCollection matches = Regex.Matches(logLine, @"\[(\w+)\]");
        string extractedString = matches[0].ToString();
        return extractedString.Substring(1, extractedString.Length - 2).ToLower();
    }

    public static string Reformat(string logLine)
    {
        return $"{Message(logLine)} ({LogLevel(logLine)})";
    }
}
