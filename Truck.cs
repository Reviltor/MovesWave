namespace MovesWave;

public sealed class Truck : Vehicle
{
    private double _payloadTons;

    public Truck(string vin, string model, decimal price, double payloadTons)
        : base(vin, model, price)
    {
        PayloadTons = payloadTons;
    }

    public double PayloadTons
    {
        get => _payloadTons;
        set => _payloadTons = value < 0 ? 0 : value;
    }

    public override string Type => "Truck";

    public override decimal CalculateTax() => Price * 0.18m;

    public override string GetDescription() => $"{base.GetDescription()}, Payload: {PayloadTons} t";
}
