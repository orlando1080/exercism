using System;
using System.Collections.Generic;

public class RemoteControlCar
{
    private int batteryPercentage = 100;
    private int distanceDrivenInMeters = 0;
    private List<string> sponsors = new();
    private int latestSerialNum = 0;


    public int BatteryPercentage { get; set; }
    public int DistanceDrivenInMeters { get; set; }
        
    public void Drive()
    {
        if (batteryPercentage > 0)
        {
            batteryPercentage -= 10;
            distanceDrivenInMeters += 2;
        }
    }

    public void SetSponsors(params string[] sponsors)
    {
        foreach (string sponsor in sponsors)
        {
            this.sponsors.Add(sponsor);
        }
    }

    public string DisplaySponsor(int sponsorNum) => sponsors[sponsorNum];

    public bool GetTelemetryData(ref int serialNum,
        out int batteryPercentage, out int distanceDrivenInMeters)
    {
        if (serialNum > latestSerialNum)
        {
            latestSerialNum = serialNum;
            batteryPercentage = this.batteryPercentage;
            distanceDrivenInMeters = this.distanceDrivenInMeters;
            return true;
        }
            serialNum = latestSerialNum;
            batteryPercentage = -1;
            distanceDrivenInMeters = -1;
        
        return false;
    }

    public static RemoteControlCar Buy()
    {
        return new RemoteControlCar();
    }
}

public class TelemetryClient
{
    private RemoteControlCar car;

    public TelemetryClient(RemoteControlCar car)
    {
        this.car = car;
    }

    public string GetBatteryUsagePerMeter(int serialNum)
    {
        int batteryPercentage = car.BatteryPercentage;
        int distanceDrivenInMeters = car.DistanceDrivenInMeters;
        if (car.GetTelemetryData(ref serialNum, out batteryPercentage, out distanceDrivenInMeters))
        {
            try
            {
                return $"usage-per-meter={(100 - batteryPercentage) / distanceDrivenInMeters}";
            }
            catch (DivideByZeroException)
            {
                return "no data";
            }
        }
        return "no data";
    }
}
