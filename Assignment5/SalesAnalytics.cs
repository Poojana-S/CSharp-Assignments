namespace Assignment5;

public record Customer(int Id, string Name, string City);

public record OrderItem(string ProductName, string Category, int Qty, decimal UnitPrice);

public record Order(int OrderId, int CustomerId, DateTime OrderDate, List<OrderItem> Items)
{
    public decimal OrderTotal => Items.Sum(i => i.Qty * i.UnitPrice);
}

public class SalesAnalytics
{
    // 1. Revenue per category (uses SelectMany + GroupBy)
    public Dictionary<string, decimal> GetRevenuePerCategory(List<Order> orders)
    {
        return orders
            .SelectMany(o => o.Items)
            .GroupBy(item => item.Category)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Qty * x.UnitPrice));
    }

    // 2. Top-N customers (uses Join + GroupBy + OrderByDescending + Take)
    public List<(string CustomerName, decimal TotalSpent)> GetTopCustomers(
        List<Order> orders, List<Customer> customers, int topN)
    {
        return orders
            .Join(customers,
                  o => o.CustomerId,
                  c => c.Id,
                  (o, c) => new { c.Name, o.OrderTotal })
            .GroupBy(x => x.Name)
            .Select(g => (CustomerName: g.Key, TotalSpent: g.Sum(x => x.OrderTotal)))
            .OrderByDescending(x => x.TotalSpent)
            .Take(topN)
            .ToList();
    }

    // 3. High/Low value partition (uses ToLookup)
    public ILookup<string, Order> PartitionOrdersByValue(List<Order> orders, decimal threshold = 5000m)
    {
        return orders.ToLookup(o => o.OrderTotal >= threshold ? "HighValue" : "LowValue");
    }

    // 4. Month-wise sales (uses GroupBy + Aggregate)
    public List<(string Month, decimal TotalSales)> GetMonthWiseSales(List<Order> orders)
    {
        return orders
            .GroupBy(o => o.OrderDate.ToString("yyyy-MM"))
            .OrderBy(g => g.Key)
            .Select(g => (
                Month: g.Key,
                TotalSales: g.Aggregate(0m, (sum, order) => sum + order.OrderTotal)
            ))
            .ToList();
    }

    // 5. Repeat customers (uses GroupBy + Where + Join + Select)
    public List<(string CustomerName, int OrderCount)> GetRepeatCustomers(
        List<Order> orders, List<Customer> customers)
    {
        return orders
            .GroupBy(o => o.CustomerId)
            .Where(g => g.Count() > 1)
            .Join(customers,
                  g => g.Key,
                  c => c.Id,
                  (g, c) => (c.Name, g.Count()))
            .ToList();
    }

    // 6. Average basket size / order value (uses Select + Aggregate)
    public decimal GetAverageBasket(List<Order> orders)
    {
        if (orders.Count == 0) return 0m;
        decimal sum = orders.Select(o => o.OrderTotal).Aggregate(0m, (acc, val) => acc + val);
        return Math.Round(sum / orders.Count, 2);
    }

    // Task 3: Using new .NET CountBy & AggregateBy operators vs GroupBy
    public void CompareNewOperatorsWithGroupBy(List<Order> orders)
    {
        var allItems = orders.SelectMany(o => o.Items).ToList();

        Console.WriteLine("CountBy (orders per customer):");
        foreach (var entry in orders.CountBy(o => o.CustomerId))
        {
            Console.WriteLine($"  Customer {entry.Key}: {entry.Value} orders");
        }

        Console.WriteLine("AggregateBy (revenue per category without creating intermediate GroupBy groups):");
        foreach (var entry in allItems.AggregateBy(
            keySelector: item => item.Category,
            seed: 0m,
            func: (acc, item) => acc + item.Qty * item.UnitPrice))
        {
            Console.WriteLine($"  {entry.Key}: {entry.Value:N2}");
        }
    }
}
