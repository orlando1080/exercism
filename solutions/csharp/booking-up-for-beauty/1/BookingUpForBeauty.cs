using System;

static class Appointment
{
    public static DateTime Schedule(string appointmentDateDescription) => DateTime.Parse(appointmentDateDescription);

    public static bool HasPassed(DateTime appointmentDate) => appointmentDate < DateTime.Now;
    

    public static bool IsAfternoonAppointment(DateTime appointmentDate) 
    {
        TimeSpan appointmentTime = appointmentDate.TimeOfDay;
        DateTime earlyAfternoon = new DateTime(1, 1, 1, 12, 0, 0);
        DateTime lateAfternoon = new DateTime(1, 1, 1, 18, 0, 0);
        return appointmentTime >= earlyAfternoon.TimeOfDay && appointmentTime < lateAfternoon.TimeOfDay;
    }

    public static string Description(DateTime appointmentDate) =>
        $"You have an appointment on {appointmentDate.ToString()}.";

    public static DateTime AnniversaryDate() => new DateTime(DateTime.Now.Year, 9, 15, 0, 0, 0);

}
