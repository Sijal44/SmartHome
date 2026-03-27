namespace SmartHome.Devices;

public class Thermostat : SmartDevice
{
    public Thermostat(string name) : base(name) { }

    public void SetTemperature(int degrees)
    {
        State = $"{degrees}°C";
        NotifyObservers();
    }
}