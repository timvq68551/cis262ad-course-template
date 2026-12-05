using System.Globalization;
using Lab01;

namespace Lab01.Tests;

// Part A checks. These test the exact behavior described in the README
// and in the comments above each method in StoreRules.cs.
[Trait("Part", "A")]
public class PartATests
{
    // Test data is written as text so the results page shows "24.99", not 24.989999.
    private static decimal Money(string text) => decimal.Parse(text, CultureInfo.InvariantCulture);

    // A1. ShippingCost (if / else if / else)

    [Theory]
    [InlineData("0.00", "5.99")]
    [InlineData("24.99", "5.99")]
    [InlineData("25.00", "3.99")]
    [InlineData("74.99", "3.99")]
    [InlineData("75.00", "0.00")]
    [InlineData("250.00", "0.00")]
    public void A1_ShippingCost_UsesThePriceBands(string orderTotal, string expected)
    {
        Assert.Equal(Money(expected), StoreRules.ShippingCost(Money(orderTotal)));
    }

    [Fact]
    public void A1_ShippingCost_NegativeTotal_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StoreRules.ShippingCost(-1.00m));
    }

    // A2. StoreHours (switch statement)

    [Theory]
    [InlineData(DayOfWeek.Monday, "9 AM - 9 PM")]
    [InlineData(DayOfWeek.Wednesday, "9 AM - 9 PM")]
    [InlineData(DayOfWeek.Friday, "9 AM - 9 PM")]
    [InlineData(DayOfWeek.Saturday, "10 AM - 6 PM")]
    [InlineData(DayOfWeek.Sunday, "Closed")]
    public void A2_StoreHours_MatchesTheSchedule(DayOfWeek day, string expected)
    {
        Assert.Equal(expected, StoreRules.StoreHours(day));
    }

    // A3. MemberDiscountRate (switch expression)

    [Theory]
    [InlineData("Gold", "0.10")]
    [InlineData("Silver", "0.05")]
    [InlineData("Bronze", "0.02")]
    [InlineData("  gOLd ", "0.10")]
    [InlineData("Platinum", "0.00")]
    [InlineData("", "0.00")]
    [InlineData(null, "0.00")]
    public void A3_MemberDiscountRate_MatchesTier(string? tier, string expected)
    {
        Assert.Equal(Money(expected), StoreRules.MemberDiscountRate(tier));
    }

    // A4. CountLowStock (foreach)

    [Fact]
    public void A4_CountLowStock_CountsOnlyItemsBelowThreshold()
    {
        int[] quantities = [12, 3, 0, 7, 4, 5];
        Assert.Equal(3, StoreRules.CountLowStock(quantities, 5));
    }

    [Fact]
    public void A4_CountLowStock_EmptyArray_ReturnsZero()
    {
        Assert.Equal(0, StoreRules.CountLowStock([], 5));
    }

    // A5. RunningTotals (for)

    [Fact]
    public void A5_RunningTotals_AddsEachDayToThePreviousTotal()
    {
        Assert.Equal([5, 15, 18, 26], StoreRules.RunningTotals([5, 10, 3, 8]));
    }

    [Fact]
    public void A5_RunningTotals_EmptyArray_ReturnsEmptyArray()
    {
        Assert.Empty(StoreRules.RunningTotals([]));
    }

    [Fact]
    public void A5_RunningTotals_DoesNotChangeTheInputArray()
    {
        int[] sales = [1, 2, 3];
        StoreRules.RunningTotals(sales);
        Assert.Equal([1, 2, 3], sales);
    }

    // A6. YearsToDouble (while)

    [Theory]
    [InlineData(1000, "0.10", 8)]
    [InlineData(1000, "0.06", 12)]
    [InlineData(500, "1.00", 1)]
    public void A6_YearsToDouble_CountsWholeYears(int balance, string rate, int expected)
    {
        Assert.Equal(expected, StoreRules.YearsToDouble(balance, Money(rate)));
    }

    [Theory]
    [InlineData("0.0")]
    [InlineData("-0.05")]
    public void A6_YearsToDouble_RateZeroOrLess_Throws(string rate)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StoreRules.YearsToDouble(1000m, Money(rate)));
    }

    // A7. ReadQuantity (do / while with TryParse)

    [Fact]
    public void A7_ReadQuantity_ValidFirstTry_ReturnsIt()
    {
        var input = new StringReader("7\n");
        var output = new StringWriter();

        Assert.Equal(7, StoreRules.ReadQuantity(input, output, 1, 10));
        Assert.Contains("Enter a quantity (1-10): ", output.ToString());
    }

    [Fact]
    public void A7_ReadQuantity_RepeatsUntilValid()
    {
        var input = new StringReader("abc\n0\n11\n4\n");
        var output = new StringWriter();

        int result = StoreRules.ReadQuantity(input, output, 1, 10);

        Assert.Equal(4, result);
        string text = output.ToString();
        int prompts = text.Split("Enter a quantity").Length - 1;
        int errors = text.Split("Invalid").Length - 1;
        Assert.Equal(4, prompts);
        Assert.Equal(3, errors);
    }

    [Fact]
    public void A7_ReadQuantity_InputRunsOut_Throws()
    {
        var input = new StringReader("nope\n");
        Assert.Throws<InvalidOperationException>(
            () => StoreRules.ReadQuantity(input, new StringWriter(), 1, 10));
    }
}
