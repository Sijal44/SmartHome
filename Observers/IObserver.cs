namespace SmartHome.Observers;

public interface IObserver
{
    void Update(string deviceName, string newState);
}