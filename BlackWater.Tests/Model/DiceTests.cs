using BlackWater.Core.Model;
using Xunit;

namespace BlackWater.Tests.Model;

public class DiceTests
{
    [Fact]
    public void DiceRules_AreSixSidedDie()
    {
        Assert.Equal(1, DiceRules.MinRoll);
        Assert.Equal(6, DiceRules.MaxRoll);
    }

    [Fact]
    public void RandomDice_ManyRolls_StayInRangeAndCoverBounds()
    {
        var dice = new RandomDice();
        var seen = new HashSet<int>();

        for (int i = 0; i < 2000; i++)
        {
            int roll = dice.Roll();
            Assert.InRange(roll, DiceRules.MinRoll, DiceRules.MaxRoll);
            seen.Add(roll);
        }

        Assert.Contains(DiceRules.MinRoll, seen);
        Assert.Contains(DiceRules.MaxRoll, seen);
    }

    [Fact]
    public void FixedDice_ReturnsValuesInOrder()
    {
        var dice = new FixedDice(4, 2, 6);

        Assert.Equal(4, dice.Roll());
        Assert.Equal(2, dice.Roll());
        Assert.Equal(6, dice.Roll());
    }

    [Fact]
    public void FixedDice_AfterLastValue_Throws()
    {
        var dice = new FixedDice(3);
        dice.Roll();

        Assert.Throws<InvalidOperationException>(() => dice.Roll());
    }

    [Fact]
    public void FixedDice_EmptySet_IsAllowedButRollThrows()
    {
        var dice = new FixedDice();

        Assert.Throws<InvalidOperationException>(() => dice.Roll());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    [InlineData(-1)]
    public void FixedDice_ValueOutOfRange_ThrowsInConstructor(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new FixedDice(3, value));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(6)]
    public void FixedDice_BoundaryValues_AreAccepted(int value)
    {
        Assert.Equal(value, new FixedDice(value).Roll());
    }
}
