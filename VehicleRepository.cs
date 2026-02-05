namespace MovesWave;

public sealed class VehicleRepository : Repository<Vehicle>
{
    public IEnumerable<Vehicle> FindByType(string type) =>
        GetAll().Where(vehicle => vehicle.Type.Equals(type, StringComparison.OrdinalIgnoreCase));
}
