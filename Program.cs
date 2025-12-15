using System;
using System.Collections.Generic;

public interface IRepository<T> where T : class
{
    void Add(T item);
    void Remove(T item);
    T GetById(int id);
    IEnumerable<T> GetAll();
}

public class Repository<T> : IRepository<T> where T : class
{
    private List<T> items = new List<T>();
    private Dictionary<int, T> idMap = new Dictionary<int, T>();
    private int nextId = 1;

    public void Add(T item)
    {
        items.Add(item);
        idMap[nextId] = item;
        Console.WriteLine($"Added: {item} (ID: {nextId})");
        nextId++;
    }

    public void Remove(T item)
    {
        items.Remove(item);
        Console.WriteLine($"Removed: {item}");
    }

    public T GetById(int id) => idMap.ContainsKey(id) ? idMap[id] : null!;

    public IEnumerable<T> GetAll() => items;
}

public class Container<T>
{
    private T[] items;
    private int index = 0;

    public Container(int capacity) => items = new T[capacity];

    public void Store(T item)
    {
        if (index < items.Length)
            items[index++] = item;
    }

    public T[] GetAll() => items[..index];
}

public class Product
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public override string ToString() => $"{Name}";
}

public class User
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public override string ToString() => $"{Name}";
}

class Program
{
    static void Main(string[] args)
    {
        var productRepo = new Repository<Product>();
        productRepo.Add(new Product { Id = 1, Name = "Laptop" });
        productRepo.Add(new Product { Id = 2, Name = "Mouse" });

        Console.WriteLine("\nProducts:");
        foreach (var p in productRepo.GetAll())
            Console.WriteLine($"  - {p}");

        var userRepo = new Repository<User>();
        userRepo.Add(new User { Id = 1, Name = "Alice" });
        userRepo.Add(new User { Id = 2, Name = "Bob" });

        Console.WriteLine("\nUsers:");
        foreach (var u in userRepo.GetAll())
            Console.WriteLine($"  - {u}");

        var container = new Container<int>(3);
        container.Store(10);
        container.Store(20);
        container.Store(30);

        Console.WriteLine("\nContainer:");
        foreach (var item in container.GetAll())
            Console.WriteLine($"  - {item}");
    }
}
