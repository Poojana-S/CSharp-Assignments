using Assignment2.Refactored;

namespace Assignment2;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("   ASSIGNMENT 2 - VEHICLE RENTAL SYSTEM       ");
        Console.WriteLine("==============================================\n");

        // Task 1: Abstract Vehicle and overridden DailyRate & LateFee
        Vehicle[] fleet =
        {
            new Car("Swift Dzire"),
            new Bike("Royal Enfield"),
            new Van("Toyota HiAce")
        };

        Console.WriteLine("--- Task 1: Polymorphism (DailyRate & LateFee) ---");
        foreach (var v in fleet)
        {
            Console.WriteLine($"{v.GetType().Name,-5} ({v.Model,-14}) | DailyRate={v.DailyRate,7:N2} | LateFee(2 days)={v.LateFee(2),7:N2}");
        }

        // Task 2: Method hiding (new) vs Overriding (override)
        Console.WriteLine("\n--- Task 2: Method Hiding (new) vs Overriding (override) ---");
        Car myCar = new Car("Honda City");
        Vehicle baseRef = myCar; // same object, base class reference

        // Overridden method -> runtime type (Car) wins even through Vehicle reference
        Console.WriteLine($"baseRef.LateFee(2) (override) : {baseRef.LateFee(2)}  (calls Car.LateFee)");
        Console.WriteLine($"myCar.LateFee(2)   (override) : {myCar.LateFee(2)}  (calls Car.LateFee)");

        // Hidden method with 'new' -> compile-time reference type wins!
        Console.WriteLine($"baseRef.GetInsuranceInfo() (new) : {baseRef.GetInsuranceInfo()}");
        Console.WriteLine($"myCar.GetInsuranceInfo()   (new) : {myCar.GetInsuranceInfo()}");

        // Task 3: Composition + Operator overloading
        Console.WriteLine("\n--- Task 3: Composition & Money Operator + ---");
        var customer = new Customer("Ananya Sharma", "DL-14-20210045");
        var rental = new Rental(myCar, customer, days: 4, lateDays: 2);
        Money total = rental.CalculateTotal();
        Console.WriteLine($"Rental for {rental.Customer.Name} ({rental.Vehicle.Model}): {total}");

        // Task 4: IDisposable + using declaration
        Console.WriteLine("\n--- Task 4: IDisposable & using declaration ---");
        string logFile = Path.Combine(AppContext.BaseDirectory, "rental_receipts.txt");
        {
            using var writer = new RentalReceiptWriter(logFile);
            writer.WriteLine($"{DateTime.Now:HH:mm:ss} | {customer.Name} | {myCar.Model} | {total}");
            Console.WriteLine($"Receipt written using 'using var' to: {logFile}");
        } // Dispose() runs automatically at the end of this block!

        // Task 5: Refactored classes (SRP)
        Console.WriteLine("\n--- Task 5: Refactored God Class (SRP) ---");
        var calc = new RentalPriceCalculator();
        var formatter = new InvoiceFormatter();
        var saver = new RentalFileSaver();

        decimal price = calc.CalculatePrice(new Van("Force Traveller"), days: 7, lateDays: 1);
        string invoice = formatter.FormatInvoice(customer, new Van("Force Traveller"), 7, price);
        saver.Save(logFile, invoice);
        Console.WriteLine(invoice);
    }
}
