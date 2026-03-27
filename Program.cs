using SmartHome.Commands;
using SmartHome.Devices;
using SmartHome.Observers;
using SmartHome.Strategies;

namespace SmartHome;

// ═══════════════════════════════════════
//  FACADE — enkelt API för hela systemet
// ═══════════════════════════════════════
class SmartHomeFacade
{
    private List<SmartDevice> _devices = new();
    private CommandInvoker _invoker = new();
    private IModeStrategy _mode = new NormalMode();
    private Logger _logger = Logger.GetInstance();

    // Observer — samma lyssnare kopplas till alla enheter
    private DashboardObserver _dashboard = new();
    private LoggerObserver _loggerObserver = new();
    private AuditObserver _auditObserver = new();

    public void AddDevice(SmartDevice device)
    {
        device.AddObserver(_dashboard);
        device.AddObserver(_loggerObserver);
        device.AddObserver(_auditObserver);
        _devices.Add(device);
        _logger.Log($"Enhet tillagd: {device.Name}");
    }

    public void SetMode(IModeStrategy mode)
    {
        _mode = mode;
        _logger.Log($"Läge ändrat till: {mode.ModeName}");
        Console.WriteLine($"\n[HUB] Läge satt till: {mode.ModeName}\n");
    }

    public void RunCommand(ICommand command)
    {
        _invoker.RunCommand(command);
    }

    public void ReplayCommands()
    {
        _invoker.ReplayLast(5);
    }

    public void MorningRoutine(Lamp lamp, Thermostat thermostat, DoorLock door)
    {
        Console.WriteLine("\n=== Morgonrutin startar ===");
        _logger.Log("Morgonrutin startad");

        if (_mode.CanTurnOnLamp())
            RunCommand(new TurnOnLampCommand(lamp));

        if (_mode.CanChangeTemperature(22))
            RunCommand(new SetTemperatureCommand(thermostat, 22));

        RunCommand(new LockDoorCommand(door));

        Console.WriteLine("=== Morgonrutin klar ===\n");
    }
}

// ═══════════════════════════════════════
//  MAIN — här kör vi programmet
// ═══════════════════════════════════════
class Program
{
    static void Main(string[] args)
    {
        var facade = new SmartHomeFacade();
        var logger = Logger.GetInstance(); // Singleton — samma instans!

        // Skapa enheter
        var lamp = new Lamp("Vardagsrumslampa");
        var thermostat = new Thermostat("Termostat");
        var door = new DoorLock("Ytterdörr");

        // Lägg till enheter via Facade
        facade.AddDevice(lamp);
        facade.AddDevice(thermostat);
        facade.AddDevice(door);

        // ── Test 1: NormalMode ──
        Console.WriteLine("╔══════════════════════════╗");
        Console.WriteLine("║      NORMAL MODE          ║");
        Console.WriteLine("╚══════════════════════════╝");
        facade.SetMode(new NormalMode());
        facade.MorningRoutine(lamp, thermostat, door);

        // ── Test 2: EcoMode ──
        Console.WriteLine("╔══════════════════════════╗");
        Console.WriteLine("║       ECO MODE            ║");
        Console.WriteLine("╚══════════════════════════╝");
        facade.SetMode(new EcoMode());
        facade.MorningRoutine(lamp, thermostat, door);

        // ── Test 3: PartyMode ──
        Console.WriteLine("╔══════════════════════════╗");
        Console.WriteLine("║      PARTY MODE           ║");
        Console.WriteLine("╚══════════════════════════╝");
        facade.SetMode(new PartyMode());
        facade.MorningRoutine(lamp, thermostat, door);

        // ── Test 4: Replay ──
        Console.WriteLine("╔══════════════════════════╗");
        Console.WriteLine("║       REPLAY              ║");
        Console.WriteLine("╚══════════════════════════╝");
        facade.ReplayCommands();

        // ── Test 5: Visa alla loggar ──
        logger.PrintAllLogs();
    }
}