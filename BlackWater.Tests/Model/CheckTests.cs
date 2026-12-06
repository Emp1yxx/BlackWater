using BlackWater.Core.Model;
using Xunit;

namespace BlackWater.Tests.Model;

public class CheckResultTests
{
    [Theory]
    // roll, stat, bonus, penalty, threshold, total, success
    [InlineData(4, 2, 0, 0, 6, 6, true)]   // ровно на пороге
    [InlineData(3, 2, 0, 0, 6, 5, false)]  // на единицу ниже
    [InlineData(3, 2, 1, 0, 6, 6, true)]   // бонус вытягивает
    [InlineData(4, 2, 0, 1, 6, 5, false)]  // помеха тянет вниз
    [InlineData(1, 0, 0, 0, 6, 1, false)]
    [InlineData(6, 2, 0, 0, 8, 8, true)]
    [InlineData(5, 2, 0, 0, 8, 7, false)]
    public void Total_AndSuccess_AreCalculated(int roll, int stat, int bonus, int penalty, int threshold, int total, bool success)
    {
        var result = new CheckResult(roll, stat, bonus, penalty, threshold);

        Assert.Equal(total, result.Total);
        Assert.Equal(success, result.Success);
    }

    [Fact]
    public void Properties_KeepPassedValues()
    {
        var result = new CheckResult(4, 2, 1, 1, 6);

        Assert.Equal(4, result.Roll);
        Assert.Equal(2, result.StatValue);
        Assert.Equal(1, result.Bonus);
        Assert.Equal(1, result.Penalty);
        Assert.Equal(6, result.Threshold);
    }
}

public class CheckServiceTests
{
    private static CheckService Service(params int[] rolls) => new CheckService(new FixedDice(rolls));

    [Fact]
    public void Constructor_NullDice_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new CheckService(null!));
    }

    [Fact]
    public void Perform_AtThreshold_IsSuccess()
    {
        var result = Service(4).Perform(TestStory.MakePlayer(), Stat.Strength, 6, 0);

        Assert.True(result.Success);
        Assert.Equal(6, result.Total);
    }

    [Fact]
    public void Perform_OneBelowThreshold_IsFailure()
    {
        var result = Service(3).Perform(TestStory.MakePlayer(), Stat.Strength, 6, 0);

        Assert.False(result.Success);
        Assert.Equal(5, result.Total);
    }

    [Fact]
    public void Perform_Bonus_IsAdded()
    {
        var result = Service(3).Perform(TestStory.MakePlayer(), Stat.Strength, 6, 1);

        Assert.True(result.Success);
        Assert.Equal(1, result.Bonus);
    }

    [Fact]
    public void Perform_UsesRequestedStat()
    {
        var player = TestStory.MakePlayer(2, 1, 0);

        Assert.True(Service(5).Perform(player, Stat.Dexterity, 6, 0).Success);   // 1 + 5
        Assert.False(Service(5).Perform(player, Stat.Will, 6, 0).Success);       // 0 + 5
    }

    [Fact]
    public void Perform_Penalty_IsSubtractedAndReportedInResult()
    {
        var player = TestStory.MakePlayer();
        player.SetPenalty(1);

        var result = Service(4).Perform(player, Stat.Strength, 6, 0);

        Assert.False(result.Success);
        Assert.Equal(5, result.Total);
        Assert.Equal(1, result.Penalty);
    }

    [Fact]
    public void Perform_ResetsPenalty_AfterSuccess()
    {
        var player = TestStory.MakePlayer();
        player.SetPenalty(1);

        Service(6).Perform(player, Stat.Strength, 6, 0);

        Assert.Equal(0, player.Penalty);
    }

    [Fact]
    public void Perform_ResetsPenalty_AfterFailure()
    {
        var player = TestStory.MakePlayer();
        player.SetPenalty(1);

        Service(1).Perform(player, Stat.Strength, 6, 0);

        Assert.Equal(0, player.Penalty);
    }

    [Fact]
    public void Perform_PenaltyActsOnlyOnce()
    {
        var player = TestStory.MakePlayer();
        player.SetPenalty(1);
        var service = Service(4, 4);

        var first = service.Perform(player, Stat.Strength, 6, 0);
        var second = service.Perform(player, Stat.Strength, 6, 0);

        Assert.False(first.Success);
        Assert.True(second.Success);
    }

    [Fact]
    public void Perform_RollsDiceExactlyOnce()
    {
        var service = Service(4);
        var player = TestStory.MakePlayer();

        service.Perform(player, Stat.Strength, 6, 0);

        Assert.Throws<InvalidOperationException>(() => service.Perform(player, Stat.Strength, 6, 0));
    }

    [Fact]
    public void Perform_NullPlayer_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => Service(4).Perform(null!, Stat.Strength, 6, 0));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(-1, 0)]
    [InlineData(6, -1)]
    public void Perform_InvalidThresholdOrBonus_Throws(int threshold, int bonus)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Service(4).Perform(TestStory.MakePlayer(), Stat.Strength, threshold, bonus));
    }

    [Fact]
    public void Perform_InvalidArguments_DoNotConsumePenaltyOrDice()
    {
        var player = TestStory.MakePlayer();
        player.SetPenalty(1);
        var service = Service(4);

        Assert.Throws<ArgumentOutOfRangeException>(() => service.Perform(player, Stat.Strength, 0, 0));

        Assert.Equal(1, player.Penalty);
        var result = service.Perform(player, Stat.Strength, 6, 0);   // кубик не потрачен
        Assert.Equal(5, result.Total);
    }
}
