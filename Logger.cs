namespace SmartHome;

public class Logger
{
    // Den enda instansen — skapas en gång, används överallt
    private static Logger? _instance;

    private List<string> _logs = new();

    // Private konstruktor — ingen kan skriva "new Logger()" utifrån
    private Logger() { }

    // Alla hämtar instansen via denna metod
    public static Logger GetInstance()
    {
        if (_instance == null)
        {
            _instance = new Logger();
        }
        return _instance;
    }

    public void Log(string message)
    {
        string entry = $"[{DateTime.Now:HH:mm:ss}] {message}";
        _logs.Add(entry);
        Console.WriteLine($"[LOGGER] {entry}");
    }

    public void PrintAllLogs()
    {
        Console.WriteLine("\n--- Alla loggar ---");
        foreach (var log in _logs)
        {
            Console.WriteLine(log);
        }
        Console.WriteLine("-------------------\n");
    }
}