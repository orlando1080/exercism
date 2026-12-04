using System.Text.RegularExpressions;

public static class Markdown
{
    private static string Wrap(string text, string tag) => $"<{tag}>{text}</{tag}>";

    private static bool IsTag(string text, string tag) => text.StartsWith($"<{tag}>");

    private static string Parse(string markdown, string delimiter, string tag)
    {
        var pattern = $"{delimiter}(.+){delimiter}";
        var replacement = $"<{tag}>$1</{tag}>";
        return Regex.Replace(markdown, pattern, replacement);
    }

    private static string Parse__(string markdown) => Parse(markdown, "__", "strong");

    private static string Parse_(string markdown) => Parse(markdown, "_", "em");

    private static string ParseText(string markdown, bool list)
    {
        var parsedText = Parse_(Parse__((markdown)));

        return list ? parsedText : Wrap(parsedText, "p");
    }

    private static string? ParseHeader(string markdown, bool list, out bool inListAfter)
    {
        var count = markdown.TakeWhile(c => c == '#').Count();

        if (count is 0 or > 6)
        {
            inListAfter = list;
            return  null;
        }

        var headerTag = $"h{count}";
        var headerHtml = Wrap(markdown[(count + 1)..], headerTag);

        inListAfter = false;

        return list ? $"</ul>{headerHtml}" : headerHtml;
    }

    private static string? ParseLineItem(string markdown, bool list, out bool inListAfter)
    {
        if (markdown.StartsWith($"*"))
        {
            var innerHtml = Wrap(ParseText(markdown[2..], true), "li");

            inListAfter = true;
            return list ? innerHtml : $"<ul>{innerHtml}";
        }

        inListAfter = list;
        return null;
    }

    private static string ParseParagraph(string markdown, bool list, out bool inListAfter)
    {
        inListAfter = false;
        return !list ? ParseText(markdown, false) : $"</ul>{ParseText(markdown, false)}";
    }

    private static string ParseLine(string markdown, bool list, out bool inListAfter)
    {
        var result = (ParseHeader(markdown, list, out inListAfter) ?? ParseLineItem(markdown, list, out inListAfter)) ??
                     ParseParagraph(markdown, list, out inListAfter);

        if (result is null)
        {
            throw new ArgumentException("Invalid markdown");
        }

        return result;
    }

    public static string Parse(string markdown)
    {
        var lines = markdown.Split('\n');
        var list = false;

        var result = lines.Select(t => ParseLine(t, list, out list)).Aggregate("", (current, lineResult) => $"{current}{lineResult}");

        return list ? $"{result}</ul>" : result;
    }
}