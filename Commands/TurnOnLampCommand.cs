using SmartHome.Devices;

namespace SmartHome.Commands;

public class TurnOnLampCommand : ICommand
{
    private Lamp _lamp;

    public TurnOnLampCommand(Lamp lamp)
    {
        _lamp = lamp;
    }

    public void Execute()
    {
        _lamp.TurnOn();
    }
}
