namespace TaskHub.Repositories;

public class Repository<T> where T : class
{
    private readonly List<T> _items = new();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public bool Remove(T item)
    {
        return _items.Remove(item);
    }

    public List<T> GetAll()
    {
        return _items;
    }

    public List<T> Find(Func<T, bool> predicate)
    {
        return _items.Where(predicate).ToList();
    }

    public void Clear()
    {
        _items.Clear();
    }

    public int Count => _items.Count;
}