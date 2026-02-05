namespace MovesWave;

public abstract class Vehicle : IDescribable
{
    private decimal _price;
    protected readonly string Vin;

    protected Vehicle(string vin, string model, decimal price)
    {
        if (string.IsNullOrWhiteSpace(vin))
        {
            throw new ArgumentException("VIN cannot be empty.", nameof(vin));
        }

        Vin = vin;
        Model = model;
        Price = price;
    }

    public string Model { get; private set; }

    public string VinCode => Vin;

    public decimal Price
    {
        get => _price;
        set => _price = value < 0 ? 0 : value;
    }

    public abstract string Type { get; }

    public abstract decimal CalculateTax();

    public virtual string GetDescription() => $"{Type} {Model} ({Vin}) - {Price:C}";

    public static bool operator >(Vehicle left, Vehicle right) => left.Price > right.Price;

    public static bool operator <(Vehicle left, Vehicle right) => left.Price < right.Price;

    public static bool operator >=(Vehicle left, Vehicle right) => left.Price >= right.Price;

    public static bool operator <=(Vehicle left, Vehicle right) => left.Price <= right.Price;
}
