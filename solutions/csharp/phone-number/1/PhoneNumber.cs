using System;
using System.Linq;
using System.Text.RegularExpressions;

public class PhoneNumber
{
    public static string Clean(string phoneNumber)
    {
        Regex regex = new Regex(@"^1?[2-9]{1}\d{2}[2-9]{1}\d{6}$");
        string cleanedPhoneNumber = string.Join("", phoneNumber.Where(char.IsDigit));

        Match match = regex.Match(cleanedPhoneNumber);

        if (!match.Success)
        {
            throw new ArgumentException("Invalid phone number");
        }

        return cleanedPhoneNumber.Length == 10 ? cleanedPhoneNumber : cleanedPhoneNumber.Substring(1, 10);
    }
}