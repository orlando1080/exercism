using System;
using System.Reflection;

public static class PlayAnalyzer
{
    public static string AnalyzeOnField(int shirtNum)
    {
        switch (shirtNum)
        {
            case 1:
                return "goalie";
            case 2:
                return "left back";
            case 3:
            case 4:
                return "center back";
            case 5:
                return "right back";
            case 6:
            case 7:
            case 8:
                return "midfielder";
            case 10:
                return "striker";
            case 11: 
                return "right wing";
            default:
                throw new ArgumentOutOfRangeException("Out of Range");
        }
    }

    public static string AnalyzeOffField(object report)
    {

         Type type = report.GetType();

        // Get all public fields
         PropertyInfo[] properties = type.GetProperties();
        foreach (var property in properties)
        {
            Console.WriteLine($"Field: {property.Name}");
        }

        // Get all public methods
        MethodInfo[] methods = type.GetMethods();
        foreach (var method in methods)
        {
            Console.WriteLine($"Method: {method.Name}");
        }
        switch (report)
        {
            case int number:
                return $"There are {number} supporters at the match.";
            case string commentary:
                return commentary;
            case Injury injury:
                return $"Oh no! {injury.GetDescription()} Medics are on the field.";
            case Foul foul:
                return foul.GetDescription();
            case Incident incident:
                return incident.GetDescription();
            case Manager manager when manager.Club != null:
                return $"{manager.Name} ({manager.Club})";
            case Manager manager:
                return $"{manager.Name}";
            default:
                throw new ArgumentException();
        }
    }
}
