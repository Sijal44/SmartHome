namespace SmartHome.Observers;

public class AuditObserver : IObserver
{
    public void Update(string deviceName, string newState)
    {
        Console.WriteLine($"[SÄKERHETSLOGG] Enhet '{deviceName}' ändrade state till '{newState}'");
    }
}