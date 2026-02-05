namespace MovesWave;

public static class Extensions
{
    public static decimal TotalValue(this IEnumerable<Vehicle> vehicles) =>
        vehicles.Sum(vehicle => vehicle.Price);

    public static string DescribeAll(this IEnumerable<IDescribable> items) =>
        string.Join(Environment.NewLine, items.Select(item => item.GetDescription()));
}
