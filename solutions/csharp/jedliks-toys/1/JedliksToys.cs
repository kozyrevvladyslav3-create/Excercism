class RemoteControlCar
{
    private int _battery = 100;
    private int _distance = 0;
    public static RemoteControlCar Buy()
    {
        return new RemoteControlCar();
    }

    public string DistanceDisplay() => $"Driven {_distance} meters";

    public string BatteryDisplay()
    {
        string text = $"Battery at {_battery}%";
        if (_battery == 0)
        {
            text = "Battery empty";
        }
        return text;
    }

    public void Drive()
    {
        if (_battery > 0)
        {
            _battery--;
            _distance += 20;
        }
        DistanceDisplay();
    }
}
