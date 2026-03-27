namespace SmartHome.Commands;

public class CommandInvoker
{
    private List<ICommand> _history = new();

    public void RunCommand(ICommand command)
    {
        command.Execute();
        _history.Add(command);
    }

    public void ReplayLast(int count = 5)
    {
        Console.WriteLine($"\n--- Replay: kör om de senaste {count} kommandona ---");
        var last = _history.TakeLast(count);
        foreach (var cmd in last)
        {
            cmd.Execute();
        }
        Console.WriteLine("--- Replay klar ---\n");
    }
}