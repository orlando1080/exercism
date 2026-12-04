using System;

class RemoteControlCar
{
    private int _speed;
    private int _batteryDrain;
    private int _batteryPercentage = 100;
    private int _distance;

    public int Distance 
    {
        get { return _distance; }
    }

    public RemoteControlCar(int speed, int batteryDrain)
    {
        this._speed = speed;
        this._batteryDrain = batteryDrain;
    }

    public bool BatteryDrained() => this._batteryPercentage < this._batteryDrain;

    public int DistanceDriven() => this._distance;

    public void Drive()
    {
        if (this._batteryPercentage >= this._batteryDrain)
        {
            this._distance += this._speed;
            this._batteryPercentage -= this._batteryDrain;
        }
    }

    public static RemoteControlCar Nitro() => new RemoteControlCar(50, 4);

}

class RaceTrack
{
    private int _distance;
    
    public RaceTrack(int distance)
    {
        this._distance = distance;
    }

    public bool TryFinishTrack(RemoteControlCar car)
    {
        while (car.Distance < this._distance && !car.BatteryDrained())
        {
            car.Drive();
        }
        return car.Distance >= this._distance;
    }
}
