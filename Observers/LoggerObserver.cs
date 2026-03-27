namespace SmartHome.Observers;

public class LoggerObserver : IObserver
{
    public void Update(string deviceName, string newState)
    {
        Console.WriteLine($"[LOGG] {DateTime.Now:HH:mm:ss} — {deviceName} ändrades till: {newState}");
    }
}