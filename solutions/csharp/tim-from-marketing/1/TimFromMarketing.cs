using System;

static class Badge
{
    public static string Print(int? id, string name, string? department) =>
    department == null && id != null ? $"[{id}] - {name} - OWNER" :
    department == null ? $"{name} - OWNER" :
    id != null ? $"[{id}] - {name} - {department.ToUpper()}" : 
    $"{name} - {department.ToUpper()}" ;
}
