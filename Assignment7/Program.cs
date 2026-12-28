using Assignment7;

Console.WriteLine("=== ASSIGNMENT 7: BANKING UTILITIES MODERNISATION ===\n");

// Task 1: Using extension methods, extension properties, and static extension properties
decimal deposit = 12500.50m;
Console.WriteLine($"Formatted: {deposit.FormatInr()} | IsPositiveAmount: {deposit.IsPositiveAmount} | DefaultMinimum: {decimal.DefaultMinimum}");

string acct = "1029384756";
Console.WriteLine($"Masked: {acct.MaskAccount()} | IsValid: {acct.IsValidAccount} | BankCode: {string.BankCode}");

// Task 2: Collection expressions & spread operator
decimal[] morning = [1000m, 2500m];
decimal[] evening = [750m, -200m, 4000m];
List<decimal> allTxns = BankingModernHelper.MergeBatches(morning, evening);

Console.WriteLine($"\nMerged batch count: {allTxns.Count}");
Console.WriteLine($"TotalAmount (extension property): {allTxns.TotalAmount.FormatInr()}");
Console.WriteLine($"CreditsOnly sum: {allTxns.CreditsOnly().TotalAmount.FormatInr()}");
Console.WriteLine($"EmptyBatch count: {IEnumerable<decimal>.EmptyBatch.Count()}");

// Task 3: Lambda with ref, in, out parameter modifiers
FeeCalculatorDelegate applyFee = (ref decimal bal, in decimal rate, out decimal fee) =>
{
    fee = bal * rate;
    bal -= fee;
};

decimal myBalance = 10000m;
decimal feeRate = 0.02m;
applyFee(ref myBalance, in feeRate, out decimal feeTaken);
Console.WriteLine($"\nAfter 2% fee -> Balance={myBalance.FormatInr()}, FeeDeducted={feeTaken.FormatInr()}");

// Task 4: nameof with unbound generic type
Console.WriteLine($"\n{BankingModernHelper.GetGenericLogMessage()}");
