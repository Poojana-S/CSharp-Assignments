using Assignment5;

Console.WriteLine("=== ASSIGNMENT 5: SALES ANALYTICS WITH LINQ ===\n");

var customers = new List<Customer>
{
    new(1, "Aarav", "Chennai"),
    new(2, "Meera", "Bengaluru"),
    new(3, "Karthik", "Hyderabad"),
    new(4, "Divya", "Pune")
};

var orders = new List<Order>
{
    new(101, 1, new DateTime(2026, 1, 12), [new("Laptop Bag", "Accessories", 2, 1200m), new("Mouse", "Electronics", 1, 800m)]),
    new(102, 2, new DateTime(2026, 1, 20), [new("Monitor", "Electronics", 1, 14500m)]),
    new(103, 1, new DateTime(2026, 2, 05), [new("Keyboard", "Electronics", 1, 2500m), new("Notebook", "Stationery", 5, 100m)]),
    new(104, 3, new DateTime(2026, 2, 14), [new("Desk Chair", "Furniture", 1, 8500m)]),
    new(105, 2, new DateTime(2026, 2, 25), [new("Pen Pack", "Stationery", 3, 200m)])
};

var analytics = new SalesAnalytics();

Console.WriteLine("1. Revenue per Category:");
foreach (var kv in analytics.GetRevenuePerCategory(orders))
    Console.WriteLine($"   {kv.Key,-12}: {kv.Value,10:N2}");

Console.WriteLine("\n2. Top 2 Customers:");
foreach (var c in analytics.GetTopCustomers(orders, customers, 2))
    Console.WriteLine($"   {c.CustomerName,-10}: {c.TotalSpent,10:N2}");

Console.WriteLine("\n3. High/Low Value Order Partition (>= 5000):");
var lookup = analytics.PartitionOrdersByValue(orders, 5000m);
Console.WriteLine($"   HighValue count = {lookup["HighValue"].Count()}, LowValue count = {lookup["LowValue"].Count()}");

Console.WriteLine("\n4. Month-Wise Sales:");
foreach (var m in analytics.GetMonthWiseSales(orders))
    Console.WriteLine($"   {m.Month}: {m.TotalSales,10:N2}");

Console.WriteLine("\n5. Repeat Customers:");
foreach (var r in analytics.GetRepeatCustomers(orders, customers))
    Console.WriteLine($"   {r.CustomerName}: {r.OrderCount} orders");

Console.WriteLine($"\n6. Average Basket Value: {analytics.GetAverageBasket(orders):N2}");

Console.WriteLine("\n--- Task 3: CountBy & AggregateBy ---");
analytics.CompareNewOperatorsWithGroupBy(orders);

// Task 4: Deferred vs Immediate Execution
Console.WriteLine("\n--- Task 4: Deferred vs Immediate Execution ---");
var highOrdersDeferred = orders.Where(o => o.OrderTotal >= 5000m); // not executed yet!
var highOrdersImmediate = orders.Where(o => o.OrderTotal >= 5000m).ToList(); // executed right now!

// Modify source list after creating queries
orders.Add(new Order(106, 4, new DateTime(2026, 2, 28), [new("Tablet", "Electronics", 1, 20000m)]));

Console.WriteLine($"Deferred query count after adding Order 106  : {highOrdersDeferred.Count()} (sees new order!)");
Console.WriteLine($"Immediate query count after adding Order 106 : {highOrdersImmediate.Count} (snapshot before add)");
