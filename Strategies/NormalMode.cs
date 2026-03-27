namespace SmartHome.Strategies;

public class NormalMode : IModeStrategy
{
    public string ModeName => "Normal";

    public bool CanTurnOnLamp() => true;

    public bool CanChangeTemperature(int degrees) => true;
}