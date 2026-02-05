namespace MovesWave;

public static class Program
{
    public static void Main()
    {
        var address = new Address("Москва", "ул. Тверская, 10");
        var dealership = new Dealership("MovesWave Авто", address);

        var sedan = new Car("VIN001", "Sedan LX", 1_200_000m, 4);
        var truck = new Truck("VIN002", "Cargo Pro", 2_450_000m, 7.5);
        var compact = new Car("VIN003", "City Mini", 900_000m, 2);

        dealership.Inventory.Add(sedan);
        dealership.Inventory.Add(truck);
        dealership.Inventory.Add(compact);

        var repository = new VehicleRepository();
        repository.Add(sedan);
        repository.Add(truck);
        repository.Add(compact);

        var customer = new Customer("Ирина", 3_000_000m);
        dealership.RegisterCustomer(customer);

        var firstVehicle = dealership.Inventory[0];
        var byVin = dealership.Inventory["VIN002"];

        var discounted = Pricing.ApplyDiscount(truck.Price, 5m);
        truck.Price = discounted;

        var mostExpensive = Pricing.FindMostExpensive(repository.GetAll(), vehicle => vehicle.Price);

        var totalValue = dealership.Inventory.List().TotalValue();
        var descriptions = new List<IDescribable> { dealership, customer, sedan, truck, compact };
        var descriptionText = descriptions.DescribeAll();

        var isSedanCheaper = sedan < truck;
        var tax = sedan.CalculateTax();

        customer.TryPurchase(sedan);

        Console.WriteLine(descriptionText);
        Console.WriteLine($"Index 0: {firstVehicle.GetDescription()}");
        Console.WriteLine($"By VIN: {byVin?.GetDescription()}");
        Console.WriteLine($"Most expensive: {mostExpensive?.GetDescription()}");
        Console.WriteLine($"Total value: {totalValue:C}");
        Console.WriteLine($"Sedan cheaper than truck: {isSedanCheaper}");
        Console.WriteLine($"Sedan tax: {tax:C}");
        Console.WriteLine($"Total dealerships: {Dealership.TotalDealerships}");
        Console.WriteLine($"Customer balance: {customer.Balance:C}");
    }
}
