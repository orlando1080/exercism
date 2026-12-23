using System.Globalization;
using System.Text;
using System;

public record LedgerEntry
(
    DateTime Date,
    string Desc,
    decimal Chg
);

public static class Ledger
{
    private const string _usLocale = "en-US";
    private const string _nlLocale = "nl-NL";
    private const string _usd = "USD";
    private const string _euro = "EUR";
    
    public static LedgerEntry CreateEntry(string date, string desc, int chng) => new(DateTime.Parse(date, CultureInfo.InvariantCulture), desc, chng / 100.0m);

    public static string Format(string currency, string locale, LedgerEntry[] entries)
    {
        ValidateCurrency(currency);

        ValidateLocale(locale);
        
        StringBuilder formatted = new(PrintHead(locale));
        
        var culture = CreateCulture(currency, locale);

        var entriesForOutput = Sort(entries);

        foreach (LedgerEntry ledgerEntry in entriesForOutput)
        {
            formatted.Append($"\n{PrintEntry(culture, ledgerEntry)}");
        }

        return formatted.ToString();
    }

    private static CultureInfo CreateCulture(string cur, string loc)
    {   
        var culture = new CultureInfo(loc, false);

        if (cur == _usd)
        {
            culture.NumberFormat.CurrencySymbol = "$";
        }
        else
        {
            culture.NumberFormat.CurrencySymbol = "€";
        }

        if (IsUsLocale(loc))
        {
            culture.NumberFormat.CurrencyNegativePattern = 0;
            culture.DateTimeFormat.ShortDatePattern = "MM/dd/yyyy";
        }
        else
        {   
            culture.NumberFormat.CurrencyNegativePattern = 12;
            culture.DateTimeFormat.ShortDatePattern = "dd/MM/yyyy";
        }
        
        return culture;
    }

    private static string PrintHead(string loc)
    {   
        string date = IsUsLocale(loc) ? "Date" : "Datum";
        string description = IsUsLocale(loc) ? "Description" : "Omschrijving" ;
        string change = IsUsLocale(loc) ? "Change" : "Verandering";
        return $"{date.PadRight(10)} | {description.PadRight(25)} | {change.PadRight(13)}";
    }

    private static string Date(IFormatProvider culture, DateTime date) => date.ToString("d", culture);

    private static string Description(string desc)
    {
        if (desc.Length > 25)
        {
            return $"{desc.Substring(0, 22)}...";
        }

        return desc;
    }

    private static string Change(IFormatProvider culture, decimal cgh)
    {
        var change = cgh.ToString("C", culture);
        
        if (cgh < 0.0m && change.Contains("-") is false)
        {
            return change;
        }
        
        return $"{change} ";
    }

    private static string PrintEntry(IFormatProvider culture, LedgerEntry entry)
    {
        var date = Date(culture, entry.Date);
        var description = Description(entry.Desc);
        var change = Change(culture, entry.Chg);
        
        return $"{date} | {description.PadRight(25)} | {change.PadLeft(13)}";
    }


    private static IEnumerable<LedgerEntry> Sort(LedgerEntry[] entries) => entries.OrderBy(e => e.Chg);
    

    private static void ValidateLocale(string loc)
    {
        if (loc == _nlLocale || loc == _usLocale)
        {
            return;
        }
        
        throw new ArgumentException("Invalid Locale");
    }

    private static void ValidateCurrency(string currency)
    {
        if (currency == _usd || currency == _euro)
        {
            return;
        }

        throw new ArgumentException("Invalid Currency");
    }

    private static bool IsUsLocale(string loc) => loc == _usLocale;
}