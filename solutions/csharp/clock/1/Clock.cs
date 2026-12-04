public class Clock : IEquatable<Clock>
{
    private readonly int _normalizedMinutes;
    private const int TotalMinutesInDay = 1440;
    
    public Clock(int hours, int minutes)
    {
        int totalMinutes = hours * 60 + minutes;
        _normalizedMinutes = (totalMinutes % TotalMinutesInDay + TotalMinutesInDay) % TotalMinutesInDay;
    }

    public int Hours => _normalizedMinutes / 60;
    public int Minutes => _normalizedMinutes % 60;

    public Clock Add(int minutesToAdd) =>
        new(0, _normalizedMinutes + minutesToAdd);

    public Clock Subtract(int minutesToSubtract) =>
        new(0, _normalizedMinutes - minutesToSubtract);

    public bool Equals(Clock other) =>
        other is not null && _normalizedMinutes == other._normalizedMinutes;

    public override bool Equals(object? obj)=> 
        Equals(obj as Clock);

    public override int GetHashCode() =>
        _normalizedMinutes.GetHashCode();  

    public override string ToString() =>
        $"{Hours:D2}:{Minutes:D2}";
}
