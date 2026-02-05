namespace MovesWave;

public sealed class Car : Vehicle
{
    private int _doors;

    public Car(string vin, string model, decimal price, int doors)
        : base(vin, model, price)
    {
        Doors = doors;
    }

    public int Doors
    {
        get => _doors;
        set => _doors = value < 2 ? 2 : value;
    }

    public override string Type => "Car";

    public override decimal CalculateTax() => Price * 0.13m;

    public override string GetDescription() => $"{base.GetDescription()}, Doors: {Doors}";
}
