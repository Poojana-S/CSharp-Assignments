namespace Assignment7.Legacy;

// BEFORE REFACTOR: Traditional static extension-method classes (C# 3 style)
public static class LegacyMoneyExtensions
{
    public static string FormatInr(this decimal amount) => $"INR {amount:N2}";
    public static bool IsPositive(this decimal amount) => amount > 0m;
}

public static class LegacyAccountExtensions
{
    public static string MaskAccount(this string accountNo)
    {
        if (string.IsNullOrEmpty(accountNo) || accountNo.Length < 4)
            return "****";
        return new string('*', accountNo.Length - 4) + accountNo[^4..];
    }
}

public static class LegacyBatchExtensions
{
    public static decimal TotalAmount(this IEnumerable<decimal> amounts) => amounts.Sum();
}
