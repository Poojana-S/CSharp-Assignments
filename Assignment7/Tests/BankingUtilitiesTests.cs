using Assignment7;
using Assignment7.Legacy;
using Xunit;

namespace Assignment7.Tests;

public class BankingUtilitiesTests
{
    [Fact]
    public void MoneyExtensions_MatchLegacyBehaviour()
    {
        decimal amt = 1500m;
        Assert.Equal(LegacyMoneyExtensions.FormatInr(amt), amt.FormatInr());
        Assert.Equal(LegacyMoneyExtensions.IsPositive(amt), amt.IsPositiveAmount);
        Assert.Equal(100m, decimal.DefaultMinimum);
    }

    [Fact]
    public void AccountExtensions_MatchLegacyBehaviour()
    {
        string acct = "1234567890";
        Assert.Equal(LegacyAccountExtensions.MaskAccount(acct), acct.MaskAccount());
        Assert.True(acct.IsValidAccount);
        Assert.Equal("HEX", string.BankCode);
    }

    [Fact]
    public void BatchExtensions_And_CollectionExpressions_Work()
    {
        var merged = BankingModernHelper.MergeBatches([100m, 200m], [300m, -50m]);
        Assert.Equal(5, merged.Count);
        Assert.Equal(LegacyBatchExtensions.TotalAmount(merged), merged.TotalAmount);
        Assert.Equal(1100m, merged.CreditsOnly().TotalAmount);
    }

    [Fact]
    public void LambdaModifiers_And_UnboundNameof_Work()
    {
        FeeCalculatorDelegate calc = (ref decimal bal, in decimal rate, out decimal fee) =>
        {
            fee = bal * rate;
            bal -= fee;
        };

        decimal b = 5000m;
        decimal r = 0.10m;
        calc(ref b, in r, out decimal f);

        Assert.Equal(4500m, b);
        Assert.Equal(500m, f);
        Assert.Contains("Dictionary", BankingModernHelper.GetGenericLogMessage());
        Assert.Contains("List", BankingModernHelper.GetGenericLogMessage());
    }
}
