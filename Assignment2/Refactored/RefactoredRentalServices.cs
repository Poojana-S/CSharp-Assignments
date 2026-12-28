namespace Assignment2.Refactored;

// Task 5 (After): Split into focused classes using Single Responsibility Principle (SRP)

public class RentalPriceCalculator
{
    public decimal CalculatePrice(Vehicle vehicle, int days, int lateDays)
    {
        decimal total = (vehicle.DailyRate * days) + vehicle.LateFee(lateDays);
        if (days >= 7)
            total *= 0.90m; // 10% discount for 7+ days
        return total;
    }
}

public class InvoiceFormatter
{
    public string FormatInvoice(Customer customer, Vehicle vehicle, int days, decimal total)
    {
        return $"[INVOICE] {customer.Name} ({customer.LicenseNo}) rented {vehicle.Model} for {days} days => INR {total:N2}";
    }
}

public class RentalFileSaver
{
    public void Save(string path, string invoiceText)
    {
        File.AppendAllText(path, invoiceText + Environment.NewLine);
    }
}
