using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public class LogParser
{
    public bool IsValidLine(string text)
    {
        string pattern = @"^\[(TRC|DBG|INF|WRN|ERR|FTL)\]";
        return Regex.IsMatch(text, pattern);
    }

    public string[] SplitLogLine(string text)
    {
        string pattern = @"<\W*\D*>";
        return Regex.Split(text, pattern);
    }

    public int CountQuotedPasswords(string lines)
    {
        string pattern = "\".*?(password).*?\"";
        MatchCollection matches = Regex.Matches(lines, pattern, RegexOptions.IgnoreCase);
        return matches.Count;
        
    }

    public string RemoveEndOfLineText(string line)
    {
        string pattern = @"end-of-line\d+";
        return Regex.Replace(line, pattern, "");
    }

    public string[] ListLinesWithPasswords(string[] lines)
    {
        List<string> logs = new List<string>();
        string pattern = @"\bpassword\w+";
        foreach (string line in lines)
        {
            if (Regex.IsMatch(line, pattern, RegexOptions.IgnoreCase))
            {
                MatchCollection matches = Regex.Matches(line, pattern, RegexOptions.IgnoreCase);
                logs.Add($"{matches[0].Value}: {line}");
            }
            else
            {
                logs.Add($"--------: {line}");
            }
        }
        return logs.ToArray();
    }
}
