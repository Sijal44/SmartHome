namespace SmartHome.Strategies;

public class EcoMode : IModeStrategy
{
    public string ModeName => "Eco";

    public bool CanTurnOnLamp()
    {
        Console.WriteLine("[ECO] Lampor är blockerade i Eco-läge!");
        return false;
    }

    public bool CanChangeTemperature(int degrees)
    {
        if (degrees > 20)
        {
            Console.WriteLine($"[ECO] Temperaturen {degrees}° är för hög! Max 20° i Eco-läge.");
            return false;
        }
        return true;
    }
}