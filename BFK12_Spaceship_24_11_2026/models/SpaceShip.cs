namespace BFK12_Spaceship_24_11_2026.models;

public class SpaceShip
{
    private string name;
    private int fuel;
    private string model;

    public string Name
    {
        get => name;
        set => name = value ?? throw new ArgumentNullException(nameof(value));
    }

    public int Fuel
    {
        get => fuel;
        set => fuel = value;
    }

    public string Model
    {
        get => model;
        set => model = value ?? throw new ArgumentNullException(nameof(value));
    }

    public SpaceShip(string name, int fuel, string model)
    {
        this.name = name;
        this.fuel = fuel;
        this.model = model;
    }
    
}