using SmartHome.Devices;

namespace SmartHome.Commands;

public class LockDoorCommand : ICommand
{
    private DoorLock _door;

    public LockDoorCommand(DoorLock door)
    {
        _door = door;
    }

    public void Execute()
    {
        _door.Lock();
    }
}