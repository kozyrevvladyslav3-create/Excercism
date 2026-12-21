class RemoteControlCar
{
    public int speed {get; set;}
    public int batteryDrain {get; set;}
    public int battery {get; set;}
    internal int distanceDriven {get; set;}
    public RemoteControlCar(int speed, int batteryDrain)
    {
        this.speed = speed;
        this.batteryDrain = batteryDrain;
        battery = 100;
        distanceDriven = 0;
    }
    public bool BatteryDrained() => battery < batteryDrain;

    public int DistanceDriven() => distanceDriven;

    public void Drive()
    {
        if (batteryDrain <= battery)
        {
            distanceDriven += speed;
            battery -= batteryDrain;
        }
    }

    public static RemoteControlCar Nitro() => new RemoteControlCar(50, 4);
}

class RaceTrack
{
    public int distance;
    public RaceTrack(int distance)
    {
        this.distance = distance;
    }
    public bool TryFinishTrack(RemoteControlCar car)
    {
        while (car.battery >= car.batteryDrain)
        {
            car.Drive();
        }
        if (car.DistanceDriven() >= distance)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}