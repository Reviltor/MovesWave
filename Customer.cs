namespace MovesWave;

public class Customer : IDescribable
{
    private decimal _balance;

    public Customer(string name, decimal balance)
    {
        Name = name;
        Balance = balance;
    }

    public string Name { get; }

    public decimal Balance
    {
        get => _balance;
        set => _balance = value < 0 ? 0 : value;
    }

    public bool TryPurchase(Vehicle vehicle)
    {
        if (vehicle.Price > Balance)
        {
            return false;
        }

        Balance -= vehicle.Price;
        return true;
    }

    public string GetDescription() => $"Customer {Name}, Balance: {Balance:C}";
}
