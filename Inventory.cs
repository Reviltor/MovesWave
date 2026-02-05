namespace MovesWave;

public class Inventory
{
    private readonly List<Vehicle> _vehicles = new();

    public int Count => _vehicles.Count;

    public Vehicle this[int index] => _vehicles[index];

    public Vehicle? this[string vin] => _vehicles.FirstOrDefault(vehicle => vehicle.VinCode.Equals(vin, StringComparison.OrdinalIgnoreCase));

    public void Add(Vehicle vehicle) => _vehicles.Add(vehicle);

    public bool Remove(Vehicle vehicle) => _vehicles.Remove(vehicle);

    public IReadOnlyList<Vehicle> List() => _vehicles.AsReadOnly();
}
