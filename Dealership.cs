namespace MovesWave;

public class Dealership : IDescribable
{
    private readonly List<Customer> _customers = new();

    public Dealership(string name, Address address)
    {
        Name = name;
        Address = address;
        Inventory = new Inventory();
        TotalDealerships++;
    }

    public static int TotalDealerships { get; private set; }

    public string Name { get; }

    public Address Address { get; }

    public Inventory Inventory { get; }

    public void RegisterCustomer(Customer customer) => _customers.Add(customer);

    public IReadOnlyList<Customer> Customers => _customers.AsReadOnly();

    public string GetDescription() => $"{Name} at {Address} (Vehicles: {Inventory.Count})";
}
