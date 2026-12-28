namespace Assignment7;

// Task 1: Three static extension classes converted to C# 14 extension members
// Includes extension methods, extension properties, and static extension members!

// 1. Money extension members on decimal
public static class MoneyExtensions
{
    extension(decimal amount)
    {
        public string FormatInr() => $"INR {amount:N2}";
        public bool IsPositiveAmount => amount > 0m; // extension property
        public static decimal DefaultMinimum => 100m; // static extension property
    }
}

// 2. Account number extension members on string
public static class AccountExtensions
{
    extension(string accountNo)
    {
        public string MaskAccount()
        {
            if (string.IsNullOrEmpty(accountNo) || accountNo.Length < 4)
                return "****";
            return new string('*', accountNo.Length - 4) + accountNo[^4..];
        }

        public bool IsValidAccount => !string.IsNullOrWhiteSpace(accountNo) && accountNo.Length >= 8;
        public static string BankCode => "HEX";
    }
}

// 3. Transaction batch extension members on IEnumerable<decimal>
public static class BatchExtensions
{
    extension(IEnumerable<decimal> amounts)
    {
        public decimal TotalAmount => amounts.Sum(); // extension property
        public IEnumerable<decimal> CreditsOnly() => amounts.Where(a => a > 0m);
        public static IEnumerable<decimal> EmptyBatch => [];
    }
}

// Task 3: Custom delegate for lambda with ref, in, out parameter modifiers
public delegate void FeeCalculatorDelegate(ref decimal balance, in decimal feeRate, out decimal deductedFee);

public static class BankingModernHelper
{
    // Task 2: Collection expressions and spread elements (..)
    public static List<decimal> MergeBatches(decimal[] morning, decimal[] evening)
    {
        List<decimal> combined = [.. morning, 500m, .. evening];
        return combined;
    }

    // Task 4: nameof with unbound generic types
    public static string GetGenericLogMessage()
    {
        return $"[LOG] Store backed by {nameof(Dictionary<,>)} and {nameof(List<>)}";
    }
}
