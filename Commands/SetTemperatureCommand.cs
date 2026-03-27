using SmartHome.Devices;

namespace SmartHome.Commands;

public class SetTemperatureCommand : ICommand
{
    private Thermostat _thermostat;
    private int _degrees;

    public SetTemperatureCommand(Thermostat thermostat, int degrees)
    {
        _thermostat = thermostat;
        _degrees = degrees;
    }

    public void Execute()
    {
        _thermostat.SetTemperature(_degrees);
    }
}