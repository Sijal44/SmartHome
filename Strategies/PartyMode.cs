namespace SmartHome.Strategies;

public class PartyMode : IModeStrategy
{
    public string ModeName => "Party";

    public bool CanTurnOnLamp()
    {
        Console.WriteLine("[PARTY] Lamporna tänds — fest!");
        return true;
    }

    public bool CanChangeTemperature(int degrees)
    {
        Console.WriteLine($"[PARTY] Temperatur sätts till {degrees}° — party on!");
        return true;
    }
}