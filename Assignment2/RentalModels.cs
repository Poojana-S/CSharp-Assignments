namespace Assignment2;

// Task 3: Money value type with + operator overloading
public struct Money
{
    public decimal Amount { get; }
    public string Currency { get; }

    public Money(decimal amount, string currency = "INR")
    {
        Amount = amount;
        Currency = currency;
    }

    // Operator overloading for adding two Money values
    public static Money operator +(Money a, Money b)
    {
        if (a.Currency != b.Currency)
            throw new InvalidOperationException("Cannot add different currencies!");

        return new Money(a.Amount + b.Amount, a.Currency);
    }

    public override string ToString() => $"{Currency} {Amount:N2}";
}

// Task 1 & 2: Abstract base class Vehicle
public abstract class Vehicle
{
    public string Model { get; set; }

    protected Vehicle(string model)
    {
        Model = model;
    }

    public abstract decimal DailyRate { get; }

    // virtual so subclasses can override it
    public virtual decimal LateFee(int lateDays)
    {
        return lateDays * 100m;
    }

    // Normal method that Car will hide using 'new'
    public string GetInsuranceInfo()
    {
        return "Basic third-party vehicle insurance";
    }
}

public class Car : Vehicle
{
    public Car(string model) : base(model) { }

    public override decimal DailyRate => 1500m;

    public override decimal LateFee(int lateDays)
    {
        return lateDays * 300m; // Car late fee is 300/day
    }

    // Task 2: Method hiding with 'new' keyword instead of 'override'
    public new string GetInsuranceInfo()
    {
        return "Car comprehensive zero-dep insurance";
    }
}

public class Bike : Vehicle
{
    public Bike(string model) : base(model) { }

    public override decimal DailyRate => 500m;

    public override decimal LateFee(int lateDays)
    {
        return lateDays * 100m;
    }
}

public class Van : Vehicle
{
    public Van(string model) : base(model) { }

    public override decimal DailyRate => 2500m;

    public override decimal LateFee(int lateDays)
    {
        return lateDays * 500m + 200m; // extra cleaning fee on late return
    }
}

public class Customer
{
    public string Name { get; set; }
    public string LicenseNo { get; set; }

    public Customer(string name, string licenseNo)
    {
        Name = name;
        LicenseNo = licenseNo;
    }
}

// Task 3: Rental composes a Vehicle and a Customer (has-a relationship)
public class Rental
{
    public Vehicle Vehicle { get; }
    public Customer Customer { get; }
    public int Days { get; }
    public int LateDays { get; }

    public Rental(Vehicle vehicle, Customer customer, int days, int lateDays = 0)
    {
        Vehicle = vehicle;
        Customer = customer;
        Days = days;
        LateDays = lateDays;
    }

    public Money CalculateTotal()
    {
        var baseRent = new Money(Vehicle.DailyRate * Days);
        var lateFee = new Money(Vehicle.LateFee(LateDays));
        return baseRent + lateFee; // uses overloaded + operator
    }
}

// Task 4: Class holding a file handle implementing IDisposable + finalizer
public class RentalReceiptWriter : IDisposable
{
    private StreamWriter? _writer;
    private bool _disposed = false;

    public RentalReceiptWriter(string filePath)
    {
        _writer = new StreamWriter(filePath, append: true);
    }

    public void WriteLine(string text)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(RentalReceiptWriter));

        _writer?.WriteLine(text);
    }

    // Standard Dispose pattern
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;

        if (disposing)
        {
            // Free managed resources like StreamWriter
            _writer?.Dispose();
            _writer = null;
        }

        // Here we would release any unmanaged handles if we had raw IntPtrs
        _disposed = true;
    }

    public void Dispose()
    {
        Dispose(true);
        // Tell GC not to run finalizer since we already cleaned up
        GC.SuppressFinalize(this);
    }

    // Finalizer (destructor) safety net in case caller forgets using/Dispose()
    ~RentalReceiptWriter()
    {
        Dispose(false);
    }
}
