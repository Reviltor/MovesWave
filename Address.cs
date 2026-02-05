namespace MovesWave;

public sealed class Address
{
    public Address(string city, string street)
    {
        City = city;
        Street = street;
    }

    public string City { get; }
    public string Street { get; }

    public override string ToString() => $"{City}, {Street}";
}
