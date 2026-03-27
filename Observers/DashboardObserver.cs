namespace SmartHome.Observers;

public class DashboardObserver : IObserver
{
    public void Update(string deviceName, string newState)
    {
        Console.WriteLine($"[DASHBOARD] {deviceName} är nu: {newState}");
    }
}