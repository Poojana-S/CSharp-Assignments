using System.Xml.Serialization;

namespace Assignment4;

public interface IEntity
{
    string Id { get; set; }
}

// Product implements IEntity (for Repository<T>) and IComparable<Product> (for default sorting)
public class Product : IEntity, IComparable<Product>
{
    // Parameterless constructor needed for new() constraint and XML serializer
    public Product() { }

    public Product(string sku, string name, string category, int stock, int reorderLevel, decimal price)
    {
        Sku = sku;
        Name = name;
        Category = category;
        Stock = stock;
        ReorderLevel = reorderLevel;
        Price = price;
    }

    public string Sku { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public int Stock { get; set; }
    public int ReorderLevel { get; set; }
    public decimal Price { get; set; }

    [XmlIgnore]
    public string Id
    {
        get => Sku;
        set => Sku = value;
    }

    // Sort by Category (asc), then Stock (desc), then Name (asc)
    public int CompareTo(Product? other)
    {
        if (other == null) return 1;

        int catCmp = string.Compare(Category, other.Category, StringComparison.OrdinalIgnoreCase);
        if (catCmp != 0) return catCmp;

        int stockCmp = other.Stock.CompareTo(Stock); // descending
        if (stockCmp != 0) return stockCmp;

        return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
    }

    public override string ToString()
    {
        return $"{Sku,-8} | {Category,-12} | Stock={Stock,3} (Min {ReorderLevel,2}) | {Price,8:N2} | {Name}";
    }
}

public class Supplier : IEntity
{
    public Supplier() { }

    public Supplier(string id, string name, string phone)
    {
        Id = id;
        Name = name;
        Phone = phone;
    }

    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public string Phone { get; set; } = "";
}

// Task 3: Generic repository with class, IEntity, and parameterless new() constraints
public class Repository<T> where T : class, IEntity, new()
{
    private readonly Dictionary<string, T> _items = new();

    public void Add(T item)
    {
        _items[item.Id] = item;
    }

    // Uses the new() constraint to create a blank entity if not found
    public T GetOrCreate(string id)
    {
        if (_items.TryGetValue(id, out T? found))
            return found;

        T created = new T();
        created.Id = id;
        _items[id] = created;
        return created;
    }

    public IEnumerable<T> GetAll() => _items.Values;
}
