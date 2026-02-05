namespace MovesWave;

public class Repository<T>
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    public bool Remove(T item) => _items.Remove(item);

    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();
}
