using System;
using System.Text.RegularExpressions;

public static class LogAnalysis 
{
    // TODO: define the 'SubstringAfter()' extension method on the `string` type
    public static string SubstringAfter(this string str, string del)
    {
        return str.Split(del)[1];
    }

    // TODO: define the 'SubstringBetween()' extension method on the `string` type
    public static string SubstringBetween(this string str, string a, string b)
    {
        Match match = Regex.Match(str, @"\" + a + @"(\w+)" + @"\" + b);
        return match.Groups[1].Value;
    }
    
    // TODO: define the 'Message()' extension method on the `string` type
    public static string Message(this string str)
    {
        return str.Split(": ")[1];
    }

    // TODO: define the 'LogLevel()' extension method on the `string` type
    public static string LogLevel(this string str)
    {
        Match match = Regex.Match(str, @"\[(\w+)\]");
        return match.Groups[1].Value;
    }
}