using System;

class WeighingMachine
{
        

    public WeighingMachine(int precision)
    {
        Precision = precision;
    }
    
    private double _weight;
    public int Precision { get; }
    public double TareAdjustment { get; set; } = 5;
    
    public double Weight 
    { 
        get
        {
            return _weight;
        } 
        
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException();
            }
            _weight = value;
        }
    }

    public string DisplayWeight
    {
        get
        {
            return $"{(_weight - TareAdjustment).ToString($"f{Precision}")} kg";;
        }
    }
}
