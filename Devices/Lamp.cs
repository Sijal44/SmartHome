namespace SmartHome.Devices;

public class Lamp : SmartDevice
{
    public Lamp(string name) : base(name) { }

    public void TurnOn()
    {
        State = "på";
        NotifyObservers();
    }

    public void TurnOff()
    {
        State = "av";
        NotifyObservers();
    }
}