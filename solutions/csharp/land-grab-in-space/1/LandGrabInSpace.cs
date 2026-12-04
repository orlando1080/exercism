using System;
using System.Collections.Generic;
using System.Linq;

public struct Coord
{
    public Coord(ushort x, ushort y)
    {
        X = x;
        Y = y;
    }

    public ushort X { get; }
    public ushort Y { get; }
}

public struct Plot
{
    public Plot(Coord coord1, Coord coord2, Coord coord3, Coord coord4)
    {
        Coord1 = coord1;
        Coord2 = coord2;
        Coord3 = coord3;
        Coord4 = coord4;
    }

    public Coord Coord1 { get; }
    public Coord Coord2 { get; }
    public Coord Coord3 { get; }
    public Coord Coord4 { get; }
}


public class ClaimsHandler
{
    private List<Plot> _plots = new();
    
    public void StakeClaim(Plot plot)
    {
        this._plots.Add(plot);    
    }

    public bool IsClaimStaked(Plot plot) => _plots.Any(x => x.GetHashCode() == plot.GetHashCode());

    public bool IsLastClaim(Plot plot) => plot.Equals(this._plots[this._plots.Count - 1]);

    public Plot GetClaimWithLongestSide()
    {
        List<double> largestLines = new();
        
        foreach (Plot plot in _plots)
        {
            double line1 = Math.Sqrt(Math.Pow((double)plot.Coord2.X - (double)plot.Coord1.X, 2) + Math.Pow((double)plot.Coord2.Y - (double)plot.Coord1.Y, 2));
            double line2 = Math.Sqrt(Math.Pow((double)plot.Coord4.X - (double)plot.Coord3.X, 2) + Math.Pow((double)plot.Coord4.Y - (double)plot.Coord3.Y, 2));
            double line3 = Math.Sqrt(Math.Pow(plot.Coord3.X - plot.Coord2.X, 2) + Math.Pow(plot.Coord3.Y - plot.Coord2.Y, 2));
            double line4 = Math.Sqrt(Math.Pow(plot.Coord4.X - plot.Coord1.X, 2) + Math.Pow(plot.Coord4.Y - plot.Coord1.Y, 2));
            largestLines.Add(Math.Max(Math.Max(line1, line2), Math.Max(line3, line4)));
        }
        
        return this._plots[largestLines.IndexOf(largestLines.Max())];
    }
}

