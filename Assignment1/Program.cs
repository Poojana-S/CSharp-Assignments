using System.Text;

namespace Assignment1;

// Consumer categories for electricity billing
enum ConsumerType
{
    Domestic,
    Commercial,
    Industrial
}

class BillCalculator
{
    // const is fixed at compile time and cannot change anywhere
    public const decimal TaxRate = 0.05m;

    // readonly can be set once in the constructor (runtime)
    public readonly string CompanyName;

    public BillCalculator(string companyName)
    {
        CompanyName = companyName;
    }

    // Task 1: Calculate slab-wise energy charge
    // 0-100: 2.50, 101-200: 4.00, 201-400: 6.00, above 400: 8.50
    public decimal CalculateSlabCharge(int units)
    {
        if (units <= 0) return 0m;

        decimal amount = 0m;

        if (units <= 100)
        {
            amount = units * 2.50m;
        }
        else if (units <= 200)
        {
            amount = (100 * 2.50m) + ((units - 100) * 4.00m);
        }
        else if (units <= 400)
        {
            amount = (100 * 2.50m) + (100 * 4.00m) + ((units - 200) * 6.00m);
        }
        else
        {
            amount = (100 * 2.50m) + (100 * 4.00m) + (200 * 6.00m) + ((units - 400) * 8.50m);
        }

        return amount;
    }

    // Task 2: switch expression for consumer category fixed charge
    public decimal GetFixedCharge(ConsumerType category) => category switch
    {
        ConsumerType.Domestic => 50m,
        ConsumerType.Commercial => 150m,
        ConsumerType.Industrial => 350m,
        _ => 50m
    };

    // Task 3: Method using ref, out, and params together
    // extraFees uses params so caller can pass 0 or more extra charges
    public void ComputeFinalBill(
        int units,
        ConsumerType category,
        ref decimal rebateOrAdjustment, // passed by ref so we can apply/update it
        out decimal baseBill,
        out decimal tax,
        out decimal surcharge,
        params decimal[] extraFees)
    {
        decimal slabAmount = CalculateSlabCharge(units);
        decimal fixedCharge = GetFixedCharge(category);
        baseBill = slabAmount + fixedCharge;

        // Add any extra fees passed via params
        foreach (decimal fee in extraFees)
        {
            baseBill += fee;
        }

        // Apply surcharge if units > 400 (10% surcharge)
        if (units > 400)
        {
            surcharge = baseBill * 0.10m;
        }
        else
        {
            surcharge = 0m;
        }

        // Rebate rule: if domestic and units <= 100, give 20 rs extra rebate
        if (category == ConsumerType.Domestic && units <= 100)
        {
            rebateOrAdjustment += 20m;
        }

        decimal taxable = baseBill + surcharge - rebateOrAdjustment;
        if (taxable < 0) taxable = 0;

        tax = taxable * TaxRate;
    }

    // Task 3 comparison: call by value vs call by ref
    public void AddBonusByValue(decimal discount)
    {
        discount += 50m; // only changes local copy
    }

    public void AddBonusByRef(ref decimal discount)
    {
        discount += 50m; // changes caller's variable directly
    }
}

internal class Program
{
    static void Main(string[] args)
    {
        var calc = new BillCalculator("Metro Power Distribution Ltd");

        Console.WriteLine("==============================================");
        Console.WriteLine("   ASSIGNMENT 1 - UTILITY BILLING CALCULATOR  ");
        Console.WriteLine("==============================================\n");

        // Sample runs with different categories
        PrintCustomerBill(calc, "Ravi Kumar", 250, ConsumerType.Domestic, 15m, 10m);
        PrintCustomerBill(calc, "Apex Bakery", 450, ConsumerType.Commercial, 25m);
        PrintCustomerBill(calc, "Steel Works", 600, ConsumerType.Industrial);

        // Boundary value test (100, 101, 200, 201, 400, 401)
        Console.WriteLine("--- Boundary Value Checks (Domestic) ---");
        int[] boundaryUnits = { 100, 101, 200, 201, 400, 401 };
        foreach (int u in boundaryUnits)
        {
            decimal rebate = 0m;
            calc.ComputeFinalBill(u, ConsumerType.Domestic, ref rebate, out decimal baseBill, out decimal tax, out decimal surcharge);
            decimal total = baseBill + surcharge - rebate + tax;
            Console.WriteLine($"Units={u,3} | Slab+Fixed={baseBill,8:N2} | Surcharge={surcharge,6:N2} | Rebate={rebate,5:N2} | Tax={tax,6:N2} | Total={total,8:N2}");
        }

        Console.WriteLine("\n--- Task 3: Call by Value vs Call by Ref ---");
        decimal myDiscount = 100m;
        calc.AddBonusByValue(myDiscount);
        Console.WriteLine($"After AddBonusByValue: myDiscount = {myDiscount} (unchanged)");
        calc.AddBonusByRef(ref myDiscount);
        Console.WriteLine($"After AddBonusByRef:   myDiscount = {myDiscount} (changed)");

        Console.WriteLine("\n--- Task 4: Checked Arithmetic & Boxing/Unboxing ---");
        try
        {
            int prevReading = int.MaxValue - 10;
            int addedUnits = 50;
            // checked throws OverflowException instead of wrapping to negative
            int newReading = checked(prevReading + addedUnits);
            Console.WriteLine($"New reading: {newReading}");
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"Overflow caught using checked: {ex.Message}");
        }

        // Boxing: int (value type) stored in object (reference type)
        int meterReading = 350;
        object boxedReading = meterReading; // boxing
        int unboxedReading = (int)boxedReading; // unboxing
        Console.WriteLine($"Boxing -> object: {boxedReading}, Unboxing -> int: {unboxedReading}");

        Console.WriteLine("\n--- Task 5: Convert.ToString vs ToString(), const vs readonly ---");
        string? nullName = null;
        Console.WriteLine($"Convert.ToString(null) returns empty string: '{Convert.ToString(nullName)}'");
        try
        {
            // calling .ToString() on null crashes with NullReferenceException
            _ = nullName!.ToString();
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("nullName.ToString() threw NullReferenceException!");
        }

        Console.WriteLine($"const TaxRate = {BillCalculator.TaxRate} (compile-time constant)");
        Console.WriteLine($"readonly CompanyName = {calc.CompanyName} (set in constructor)");
    }

    static void PrintCustomerBill(BillCalculator calc, string customerName, int units, ConsumerType category, params decimal[] extras)
    {
        decimal rebate = 10m;
        calc.ComputeFinalBill(units, category, ref rebate, out decimal baseBill, out decimal tax, out decimal surcharge, extras);
        decimal finalTotal = baseBill + surcharge - rebate + tax;

        // Task 5: Raw string literal for header + StringBuilder for dynamic lines
        string header = $"""
            ----------------------------------------------
            Company  : {calc.CompanyName}
            Customer : {customerName} ({category})
            ----------------------------------------------
            """;

        var sb = new StringBuilder();
        sb.AppendLine(header);
        sb.AppendLine($"Units Consumed : {units}");
        sb.AppendLine($"Base + Fixed   : {baseBill,10:N2}");
        sb.AppendLine($"Surcharge      : {surcharge,10:N2}");
        sb.AppendLine($"Rebate         : -{rebate,9:N2}");
        sb.AppendLine($"Tax (5%)       : {tax,10:N2}");
        sb.AppendLine($"Net Payable    : {finalTotal,10:N2}");
        sb.AppendLine("----------------------------------------------");

        Console.WriteLine(sb.ToString());
    }
}
