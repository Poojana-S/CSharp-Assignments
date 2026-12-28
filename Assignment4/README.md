# Assignment 4 – Retail Inventory Manager

## Collection Choice Note
1. **`Dictionary<string, Product>`**: Used for the main SKU store because look-ups, updates, and deletes by SKU key are O(1) average time.
2. **`List<Product>` + `IComparable<Product>` / `Comparison<Product>`**: Used when we need custom sorted reports (`Category` asc, `Stock` desc, `Name` asc), since a `Dictionary` is not ordered by value fields.
3. **`Repository<T> where T : class, IEntity, new()`**: Keeps reusable storage logic for both `Product` and `Supplier`, while `new()` lets `GetOrCreate` instantiate a new object when missing.
4. **`ConcurrentDictionary<string, int>`**: Used for multi-task stock updates because `AddOrUpdate` is thread-safe. A regular `Dictionary` is unsafe under concurrent writes—multiple threads resizing or modifying its internal buckets can throw exceptions or lose updates.
5. **`StreamReader` for 100 MB file**: Reads one line at a time instead of `File.ReadAllText`/`ReadAllLines`, avoiding high memory usage and Large Object Heap spikes.
