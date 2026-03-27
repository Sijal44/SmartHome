namespace SmartHome.Devices;

public class DoorLock : SmartDevice
{
    public DoorLock(string name) : base(name) { }

    public void Lock()
    {
        State = "låst";
        NotifyObservers();
    }

    public void Unlock()
    {
        State = "olåst";
        NotifyObservers();
    }
}