using SmartHome.Observers;

namespace SmartHome.Devices;

public abstract class SmartDevice : ISubject
{
    public string Name { get; }
    protected string State { get; set; } = "off";

    private List<IObserver> _observers = new();

    public SmartDevice(string name)
    {
        Name = name;
    }

    public void AddObserver(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void RemoveObserver(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void NotifyObservers()
    {
        foreach (var observer in _observers)
        {
            observer.Update(Name, State);
        }
    }
}