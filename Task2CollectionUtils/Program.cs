using System;
using System.Collections.Generic;

public class Product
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

public static class CollectionUtils
{
    public static List<T> Distinct<T>(List<T> source)
    {
        List<T> result = new List<T>();
        HashSet<T> seen = new HashSet<T>();

        foreach (T item in source)
        {
            if (!seen.Contains(item))
            {
                seen.Add(item);
                result.Add(item);
            }
        }

        return result;
    }

    public static Dictionary<TKey, List<TValue>> GroupBy<TValue, TKey>(
        List<TValue> source,
        Func<TValue, TKey> keySelector) where TKey : notnull
    {
        Dictionary<TKey, List<TValue>> result = new Dictionary<TKey, List<TValue>>();

        foreach (TValue item in source)
        {
            TKey key = keySelector(item);

            if (!result.ContainsKey(key))
            {
                result[key] = new List<TValue>();
            }

            result[key].Add(item);
        }

        return result;
    }

    public static Dictionary<TKey, TValue> Merge<TKey, TValue>(
        Dictionary<TKey, TValue> first,
        Dictionary<TKey, TValue> second,
        Func<TValue, TValue, TValue> conflictResolver) where TKey : notnull
    {
        Dictionary<TKey, TValue> result = new Dictionary<TKey, TValue>();

        foreach (KeyValuePair<TKey, TValue> pair in first)
        {
            result[pair.Key] = pair.Value;
        }

        foreach (KeyValuePair<TKey, TValue> pair in second)
        {
            if (result.ContainsKey(pair.Key))
            {
                result[pair.Key] = conflictResolver(result[pair.Key], pair.Value);
            }
            else
            {
                result[pair.Key] = pair.Value;
            }
        }

        return result;
    }

    public static T MaxBy<T, TKey>(List<T> source, Func<T, TKey> selector)
        where TKey : IComparable<TKey>
    {
        if (source.Count == 0)
        {
            throw new InvalidOperationException("Коллекция пуста");
        }

        T maxItem = source[0];
        TKey maxValue = selector(source[0]);

        for (int i = 1; i < source.Count; i++)
        {
            TKey currentValue = selector(source[i]);

            if (currentValue.CompareTo(maxValue) > 0)
            {
                maxValue = currentValue;
                maxItem = source[i];
            }
        }

        return maxItem;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("=== Distinct<int> ===");

        List<int> numbers = new List<int> { 1, 2, 2, 3, 1, 4, 5, 4 };
        List<int> distinctNumbers = CollectionUtils.Distinct(numbers);
        PrintList(distinctNumbers);

        Console.WriteLine();
        Console.WriteLine("=== Distinct<string> ===");

        List<string> names = new List<string> { "cat", "dog", "cat", "bird", "dog", "fish" };
        List<string> distinctNames = CollectionUtils.Distinct(names);
        PrintList(distinctNames);

        Console.WriteLine();
        Console.WriteLine("=== GroupBy по длине слова ===");

        List<string> words = new List<string>
        {
            "one", "two", "three", "four", "cat", "hello", "hi"
        };

        Dictionary<int, List<string>> groupedWords =
            CollectionUtils.GroupBy(words, word => word.Length);

        foreach (KeyValuePair<int, List<string>> pair in groupedWords)
        {
            Console.Write($"Длина {pair.Key}: ");
            PrintList(pair.Value);
        }

        Console.WriteLine();
        Console.WriteLine("=== Merge словарей ===");

        Dictionary<string, int> firstCounter = new Dictionary<string, int>
        {
            { "apple", 2 },
            { "banana", 1 },
            { "orange", 3 }
        };

        Dictionary<string, int> secondCounter = new Dictionary<string, int>
        {
            { "apple", 5 },
            { "banana", 4 },
            { "grape", 7 }
        };

        Dictionary<string, int> mergedCounter =
            CollectionUtils.Merge(firstCounter, secondCounter, (a, b) => a + b);

        foreach (KeyValuePair<string, int> pair in mergedCounter)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

        Console.WriteLine();
        Console.WriteLine("=== MaxBy для Product ===");

        List<Product> products = new List<Product>
        {
            new Product(1, "Keyboard", 800),
            new Product(2, "Monitor", 10000),
            new Product(3, "USB Cable", 300),
            new Product(4, "SSD", 7000)
        };

        Product mostExpensiveProduct =
            CollectionUtils.MaxBy(products, p => p.Price);

        Console.WriteLine("Самый дорогой товар:");
        Console.WriteLine(mostExpensiveProduct);
    }

    private static void PrintList<T>(List<T> list)
    {
        foreach (T item in list)
        {
            Console.Write($"{item} ");
        }

        Console.WriteLine();
    }
}