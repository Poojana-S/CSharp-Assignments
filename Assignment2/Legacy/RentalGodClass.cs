namespace Assignment2.Legacy;

// Task 5 (Before): "God class" doing everything in one giant class
// It handles validation, pricing, customer discount, invoice formatting, and file saving all together.
public class RentalGodClass
{
    public void ProcessEverything(string customerName, string vehicleType, int days, int lateDays, string logPath)
    {
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("Invalid customer");

        decimal rate = 0m;
        decimal lateFee = 0m;
        if (vehicleType == "Car") { rate = 1500m; lateFee = lateDays * 300m; }
        else if (vehicleType == "Bike") { rate = 500m; lateFee = lateDays * 100m; }
        else if (vehicleType == "Van") { rate = 2500m; lateFee = lateDays * 500m + 200m; }

        decimal total = (rate * days) + lateFee;
        if (days >= 7) total *= 0.90m; // weekly discount

        string invoice = $"Customer: {customerName}, Vehicle: {vehicleType}, Total: {total}";
        File.AppendAllText(logPath, invoice + Environment.NewLine);
    }
}
