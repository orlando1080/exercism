using System;
using System.Collections.Generic;
using System.Linq;

public class GradeSchool
{
    private readonly Dictionary<string, int> _gradeScores = new();
    public bool Add(string student, int grade) => _gradeScores.TryAdd(student, grade);

    public IEnumerable<string> Roster() => _gradeScores.OrderBy(x => x.Value).ThenBy(x => x.Key).ToDictionary().Keys;

    public IEnumerable<string> Grade(int grade) => _gradeScores.Where(x => x.Value == grade).OrderBy(x => x.Key).ToDictionary().Keys;
}