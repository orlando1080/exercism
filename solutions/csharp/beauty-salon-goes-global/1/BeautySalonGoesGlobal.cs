using System;
using System.Globalization;


public enum Location
{
    NewYork,
    London,
    Paris
}

public enum AlertLevel
{
    Early,
    Standard,
    Late
}

public static class Appointment
{
    public static DateTime ShowLocalTime(DateTime dtUtc) => TimeZoneInfo.ConvertTime(dtUtc, TimeZoneInfo.Local);

    public static DateTime Schedule(string appointmentDateDescription, Location location)
    {
        string id = "";
        switch (location)
        {
            case Location.NewYork:
                id = "Eastern Standard Time";
                break;
            
            case Location.London:
                id = "GMT Standard Time";
                break;
                
            case Location.Paris:
                id = "W. Europe Standard Time";
                break;
        }
        
        DateTime dateTime = DateTime.Parse(appointmentDateDescription);
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(id);
        return TimeZoneInfo.ConvertTimeToUtc(dateTime, timeZone);
    }

    public static DateTime GetAlertTime(DateTime appointment, AlertLevel alertLevel)
    {
        switch (alertLevel)
        {
            case AlertLevel.Early:
                return appointment - TimeSpan.FromDays(1);

            case AlertLevel.Standard:
                return appointment - TimeSpan.FromMinutes(105);

            case AlertLevel.Late:
                return appointment - TimeSpan.FromMinutes(30);

            default:
                return appointment;
        }   
    }

    public static bool HasDaylightSavingChanged(DateTime dt, Location location)
    {
        string id = "";
        switch (location)
        {
            case Location.NewYork:
                id = "Eastern Standard Time";
                break;
            
            case Location.London:
                id = "GMT Standard Time";
                break;
                
            case Location.Paris:
                id = "W. Europe Standard Time";
                break;
        }

        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(id);
    
        return timeZone.IsDaylightSavingTime(dt + TimeSpan.FromDays(7)) || timeZone.IsDaylightSavingTime(dt - TimeSpan.FromDays(7));
    }

    public static DateTime NormalizeDateTime(string dtStr, Location location)
    {
        DateTime parsedDate;
        string countryCode = "";
        switch (location)
        {
            case Location.London:
            case Location.Paris:
                countryCode = "en-GB";
                break;

            case Location.NewYork:
                countryCode = "en-US";
                break;
        }
        CultureInfo cultureInfo = new CultureInfo(countryCode);
        if (DateTime.TryParse(dtStr, cultureInfo, DateTimeStyles.None, out parsedDate))
        {
            return parsedDate;
        }
        return DateTime.MinValue;
    }
}
