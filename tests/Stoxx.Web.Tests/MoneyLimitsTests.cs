using Stoxx.Web;
using Xunit;

namespace Stoxx.Web.Tests;

public sealed class MoneyLimitsTests
{
    public static TheoryData<decimal, bool> AmountCases => new()
    {
        { 0m, true },
        { 1.23m, true },
        { 1.230m, true },
        { MoneyLimits.MaximumAmount, true },
        { -0.01m, false },
        { 1.234m, false },
        { MoneyLimits.MaximumAmount + 0.01m, false }
    };

    [Theory]
    [MemberData(nameof(AmountCases))]
    public void IsValid_enforces_nonnegative_maximum_and_cent_precision(decimal amount, bool expected)
    {
        Assert.Equal(expected, MoneyLimits.IsValid(amount));
    }
}
