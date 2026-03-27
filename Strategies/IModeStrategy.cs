namespace SmartHome.Strategies;

public interface IModeStrategy
{
    string ModeName { get; }
    bool CanTurnOnLamp();
    bool CanChangeTemperature(int degrees);
}