using Lab01;

namespace Lab01.Tests;

// Part B checks are deliberately basic. They confirm your methods exist,
// return sensible values and agree with each other. Passing them does NOT
// mean Part B is finished: the rest is graded by hand with the rubric.
[Trait("Part", "B")]
public class PartBTests
{
    [Fact]
    public void B1_SmallBronzePurchase_EarnsOnePointPerWholeDollar()
    {
        Assert.Equal(10, LoyaltyRewards.PointsForPurchase(10.75m, "Bronze"));
    }

    [Fact]
    public void B1_HigherTiers_NeverEarnFewerPoints()
    {
        int bronze = LoyaltyRewards.PointsForPurchase(40.00m, "Bronze");
        int silver = LoyaltyRewards.PointsForPurchase(40.00m, "Silver");
        int gold = LoyaltyRewards.PointsForPurchase(40.00m, "Gold");

        Assert.True(silver >= bronze, "Silver should earn at least as much as Bronze.");
        Assert.True(gold >= silver, "Gold should earn at least as much as Silver.");
    }

    [Fact]
    public void B2_NoPurchases_EarnsZero()
    {
        Assert.Equal(0, LoyaltyRewards.TotalPoints([], "Gold"));
    }

    [Fact]
    public void B2_Total_MatchesTheSumOfEachPurchase()
    {
        decimal[] purchases = [12.50m, 40.00m, 99.99m];
        int expected = 0;
        foreach (decimal p in purchases)
        {
            expected += LoyaltyRewards.PointsForPurchase(p, "Silver");
        }

        Assert.Equal(expected, LoyaltyRewards.TotalPoints(purchases, "Silver"));
    }

    [Fact]
    public void B3_RewardLevel_ReturnsText_AndChangesWithPoints()
    {
        string none = LoyaltyRewards.RewardLevel(0);
        string top = LoyaltyRewards.RewardLevel(5000);

        Assert.False(string.IsNullOrWhiteSpace(none));
        Assert.False(string.IsNullOrWhiteSpace(top));
        Assert.NotEqual(none, top);
    }
}
