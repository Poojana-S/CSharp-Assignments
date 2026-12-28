using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using System.Xml.Serialization;
using Assignment4;

// Task 1: Store inventory in Dictionary<string, Product>
var inventory = new Dictionary<string, Product>(StringComparer.OrdinalIgnoreCase);

void AddProduct(Product p) => inventory.Add(p.Sku, p);

bool UpdateStock(string sku, int newStock)
{
    if (inventory.TryGetValue(sku, out var prod))
    {
        prod.Stock = newStock;
        return true;
    }
    return false;
}

bool RemoveProduct(string sku) => inventory.Remove(sku);

List<Product> GetLowStock() =>
    inventory.Values.Where(p => p.Stock <= p.ReorderLevel).ToList();

Console.WriteLine("=== ASSIGNMENT 4: RETAIL INVENTORY MANAGER ===\n");

AddProduct(new Product("SKU-101", "Wireless Mouse", "Electronics", 40, 15, 799m));
AddProduct(new Product("SKU-102", "USB-C Hub", "Electronics", 8, 15, 1499m));
AddProduct(new Product("SKU-103", "Keyboard", "Electronics", 40, 10, 2499m));
AddProduct(new Product("SKU-201", "A4 Paper Pack", "Stationery", 90, 25, 320m));
AddProduct(new Product("SKU-202", "Marker Set", "Stationery", 5, 10, 150m));
AddProduct(new Product("SKU-999", "Old Cable", "Electronics", 2, 5, 99m));

UpdateStock("SKU-101", 35);
RemoveProduct("SKU-999");

Console.WriteLine("--- Task 1: Low-Stock Reorder Alerts ---");
foreach (var p in GetLowStock())
{
    Console.WriteLine($"REORDER: {p}");
}

// Task 2: Sort by Category, Stock desc, Name using IComparable and Comparison<Product>
Console.WriteLine("\n--- Task 2: Sorted via IComparable<Product> ---");
var list1 = inventory.Values.ToList();
list1.Sort();
foreach (var p in list1) Console.WriteLine(p);

Console.WriteLine("\n--- Task 2: Sorted via Comparison<Product> delegate ---");
var list2 = inventory.Values.ToList();
list2.Sort((a, b) =>
{
    int cmp = string.Compare(a.Category, b.Category, StringComparison.OrdinalIgnoreCase);
    if (cmp != 0) return cmp;
    cmp = b.Stock.CompareTo(a.Stock);
    if (cmp != 0) return cmp;
    return string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase);
});
foreach (var p in list2) Console.WriteLine(p);

// Task 3: Generic Repository<T> for Product and Supplier
Console.WriteLine("\n--- Task 3: Generic Repository<T> ---");
var prodRepo = new Repository<Product>();
foreach (var p in inventory.Values) prodRepo.Add(p);
var placeholderProd = prodRepo.GetOrCreate("SKU-NEW");
Console.WriteLine($"Product repo count = {prodRepo.GetAll().Count()}, Placeholder Id = {placeholderProd.Id}");

var supplierRepo = new Repository<Supplier>();
supplierRepo.Add(new Supplier("SUP-1", "TechDistributors", "9876543210"));
supplierRepo.Add(new Supplier("SUP-2", "OfficeWorld", "9123456780"));
Console.WriteLine($"Supplier repo count = {supplierRepo.GetAll().Count()}");

// Task 4: ConcurrentDictionary for parallel updates
Console.WriteLine("\n--- Task 4: ConcurrentDictionary Parallel Stock Updates ---");
// Note: Plain Dictionary is NOT thread-safe! Multiple threads resizing/writing can corrupt buckets or lose updates.
var concurrentStock = new ConcurrentDictionary<string, int>();
concurrentStock["SKU-101"] = 0;

Task[] workers = new Task[10];
for (int i = 0; i < workers.Length; i++)
{
    workers[i] = Task.Run(() =>
    {
        for (int j = 0; j < 1000; j++)
        {
            concurrentStock.AddOrUpdate("SKU-101", 1, (_, oldVal) => oldVal + 1);
        }
    });
}
Task.WaitAll(workers);
Console.WriteLine($"Expected stock = 10000, Actual ConcurrentDictionary stock = {concurrentStock["SKU-101"]}");

// Task 5: JSON & XML export/import + size comparison + 100 MB streaming read
Console.WriteLine("\n--- Task 5: JSON & XML Export/Import Comparison ---");
string outDir = Path.Combine(AppContext.BaseDirectory, "output");
Directory.CreateDirectory(outDir);

string jsonPath = Path.Combine(outDir, "inventory.json");
string xmlPath = Path.Combine(outDir, "inventory.xml");

var exportList = list1;
string jsonText = JsonSerializer.Serialize(exportList, new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText(jsonPath, jsonText);

var xmlSerializer = new XmlSerializer(typeof(List<Product>));
using (var fs = File.Create(xmlPath))
{
    xmlSerializer.Serialize(fs, exportList);
}

long jsonBytes = new FileInfo(jsonPath).Length;
long xmlBytes = new FileInfo(xmlPath).Length;

var fromJson = JsonSerializer.Deserialize<List<Product>>(File.ReadAllText(jsonPath))!;
List<Product> fromXml;
using (var fs = File.OpenRead(xmlPath))
{
    fromXml = (List<Product>)xmlSerializer.Deserialize(fs)!;
}

Console.WriteLine($"JSON file size: {jsonBytes} bytes (imported {fromJson.Count} items)");
Console.WriteLine($"XML  file size: {xmlBytes} bytes (imported {fromXml.Count} items)");

// Task 5b: Streaming a ~100 MB file line by line without loading it into memory
Console.WriteLine("\n--- Task 5b: Streaming ~100 MB File ---");
string bigFile = Path.Combine(Path.GetTempPath(), "assignment4_100mb_test.csv");
try
{
    // Write ~100 MB of sample SKU lines
    using (var sw = new StreamWriter(bigFile))
    {
        string sampleLine = "SKU-101,Wireless Mouse,Electronics,35,799.00,Warehouse-North-Aisle-12";
        // ~68 bytes per line -> 1,550,000 lines ~ 105 MB
        for (int i = 0; i < 1_550_000; i++)
        {
            sw.WriteLine(sampleLine);
        }
    }

    double sizeMb = new FileInfo(bigFile).Length / (1024.0 * 1024.0);
    var watch = Stopwatch.StartNew();
    long lineCount = 0;

    // StreamReader reads one line at a time using a small buffer, keeping memory low
    using (var sr = new StreamReader(bigFile))
    {
        while (sr.ReadLine() != null)
        {
            lineCount++;
        }
    }
    watch.Stop();
    long memoryMb = GC.GetTotalMemory(false) / (1024 * 1024);
    Console.WriteLine($"Streamed {sizeMb:F1} MB ({lineCount:N0} lines) in {watch.ElapsedMilliseconds} ms | Managed Heap ~ {memoryMb} MB");
}
finally
{
    if (File.Exists(bigFile))
        File.Delete(bigFile);
}
