using System;

public class SpaceAge(int seconds)
{
    private const int EarthYearInSeconds = 31557600;
    public double OnEarth() => GetSpaceAge(1);

    public double OnMercury() => GetSpaceAge(0.2408467);

    public double OnVenus() => GetSpaceAge(0.61519726);

    public double OnMars() => GetSpaceAge(1.8808158);

    public double OnJupiter() => GetSpaceAge(11.862615);

    public double OnSaturn() => GetSpaceAge(29.447498);

    public double OnUranus() => GetSpaceAge(84.016846);

    public double OnNeptune() => GetSpaceAge(164.79132);

    private double GetSpaceAge(double planet) => Math.Round(((double)seconds / EarthYearInSeconds) / planet, 2);
}