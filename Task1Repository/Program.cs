using System;
using System.Collections.Generic;

public interface IEntity
{
    int Id { get; }
}

public class Repository<T> where T : IEntity
{
    private readonly Dictionary<int, T> _items = new Dictionary<int, T>();

    public int Count
    {
        get { return _items.Count; }
    }

    public void Add(T item)
    {
        if (_items.ContainsKey(item.Id))
        {
            throw new InvalidOperationException($"Элемент с Id = {item.Id} уже существует");
        }

        _items[item.Id] = item;
    }

    public bool Remove(int id)
    {
        return _items.Remove(id);
    }

    public T? GetById(int id)
    {
        if (_items.TryGetValue(id, out T? item))
        {
            return item;
        }

        return default;
    }

    public IReadOnlyList<T> GetAll()
    {
        List<T> result = new List<T>();

        foreach (KeyValuePair<int, T> pair in _items)
        {
            result.Add(pair.Value);
        }

        return result;
    }

    public IReadOnlyList<T> Find(Predicate<T> predicate)
    {
        List<T> result = new List<T>();

        foreach (KeyValuePair<int, T> pair in _items)
        {
            if (predicate(pair.Value))
            {
                result.Add(pair.Value);
            }
        }

        return result;
    }
}

public class Product : IEntity
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }

    public Product(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return $"Product: Id={Id}, Name={Name}, Price={Price}";
    }
}

public class User : IEntity
{
    public int Id { get; }
    public string Name { get; }
    public string Email { get; }

    public User(int id, string name, string email)
    {
        Id = id;
        Name = name;
        Email = email;
    }

    public override string ToString()
    {
        return $"User: Id={Id}, Name={Name}, Email={Email}";
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== Repository<Product> ===");

        Repository<Product> productRepository = new Repository<Product>();

        productRepository.Add(new Product(1, "Laptop", 1500));
        productRepository.Add(new Product(2, "Mouse", 500));
        productRepository.Add(new Product(3, "Phone", 1200));

        Console.WriteLine($"Количество продуктов: {productRepository.Count}");

        Product? product = productRepository.GetById(1);
        Console.WriteLine("Продукт с Id = 1:");
        Console.WriteLine(product);

        Console.WriteLine("Продукты дороже 1000:");
        IReadOnlyList<Product> expensiveProducts = productRepository.Find(p => p.Price > 1000);

        foreach (Product p in expensiveProducts)
        {
            Console.WriteLine(p);
        }

        Console.WriteLine("Попытка добавить дубликат:");

        try
        {
            productRepository.Add(new Product(1, "Another Laptop", 2000));
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        bool removed = productRepository.Remove(2);
        Console.WriteLine($"Удалили продукт с Id = 2: {removed}");
        Console.WriteLine($"Количество продуктов после удаления: {productRepository.Count}");

        Console.WriteLine();
        Console.WriteLine("=== Repository<User> ===");

        Repository<User> userRepository = new Repository<User>();

        userRepository.Add(new User(1, "Ivan", "ivan@mail.ru"));
        userRepository.Add(new User(2, "Anna", "anna@mail.ru"));

        Console.WriteLine("Все пользователи:");
        foreach (User user in userRepository.GetAll())
        {
            Console.WriteLine(user);
        }

        User? userById = userRepository.GetById(2);
        Console.WriteLine("Пользователь с Id = 2:");
        Console.WriteLine(userById);
    }
}