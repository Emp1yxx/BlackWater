using System.Text.Json;
using BlackWater.Core.Model;
using Xunit;

namespace BlackWater.Tests.Model;

public class PlayerTests
{
    [Fact]
    public void NewPlayer_HasZeroStats_EmptyInventory_NoPenalty()
    {
        var player = new Player();

        Assert.Equal(0, player.GetStat(Stat.Strength));
        Assert.Equal(0, player.GetStat(Stat.Dexterity));
        Assert.Equal(0, player.GetStat(Stat.Will));
        Assert.Empty(player.Inventory);
        Assert.Equal(0, player.Penalty);
    }

    [Theory]
    [InlineData(2, 1, 0)]
    [InlineData(2, 0, 1)]
    [InlineData(1, 2, 0)]
    [InlineData(0, 2, 1)]
    [InlineData(1, 0, 2)]
    [InlineData(0, 1, 2)]
    [InlineData(1, 1, 1)]
    public void DistributePoints_ValidCombination_SetsStats(int strength, int dexterity, int will)
    {
        var player = new Player();

        player.DistributePoints(strength, dexterity, will);

        Assert.Equal(strength, player.GetStat(Stat.Strength));
        Assert.Equal(dexterity, player.GetStat(Stat.Dexterity));
        Assert.Equal(will, player.GetStat(Stat.Will));
    }

    [Theory]
    [InlineData(3, 0, 0)]
    [InlineData(2, 2, 0)]
    [InlineData(1, 1, 0)]
    [InlineData(0, 0, 0)]
    [InlineData(2, 1, 1)]
    [InlineData(-1, 2, 2)]
    [InlineData(4, -1, 0)]
    public void DistributePoints_InvalidCombination_ThrowsAndKeepsOldStats(int strength, int dexterity, int will)
    {
        var player = new Player();
        player.DistributePoints(1, 1, 1);

        Assert.ThrowsAny<ArgumentException>(() => player.DistributePoints(strength, dexterity, will));

        Assert.Equal(1, player.GetStat(Stat.Strength));
        Assert.Equal(1, player.GetStat(Stat.Dexterity));
        Assert.Equal(1, player.GetStat(Stat.Will));
    }

    [Fact]
    public void GetStat_MissingKey_ReturnsZero()
    {
        var player = new Player();
        player.Stats.Remove(Stat.Will);

        Assert.Equal(0, player.GetStat(Stat.Will));
    }

    [Fact]
    public void AddItem_NewItem_IsAddedAndFound()
    {
        var player = new Player();

        Assert.True(player.AddItem(new Item("rusty_knife", "Ржавый нож")));

        Assert.True(player.HasItem("rusty_knife"));
        Assert.Single(player.Inventory);
    }

    [Fact]
    public void AddItem_Duplicate_ReturnsFalse()
    {
        var player = new Player();
        player.AddItem(new Item("doll", "Кукла"));

        Assert.False(player.AddItem(new Item("doll", "Кукла")));

        Assert.Single(player.Inventory);
    }

    [Fact]
    public void AddItem_FourthItem_ReturnsFalse()
    {
        var player = new Player();
        player.AddItem(new Item("a", "A"));
        player.AddItem(new Item("b", "B"));
        player.AddItem(new Item("c", "C"));

        Assert.False(player.AddItem(new Item("d", "D")));

        Assert.Equal(3, player.Inventory.Count);
        Assert.False(player.HasItem("d"));
    }

    [Fact]
    public void AddItem_Null_ReturnsFalse()
    {
        Assert.False(new Player().AddItem(null!));
    }

    [Fact]
    public void RemoveItem_Existing_ReturnsTrueAndRemoves()
    {
        var player = new Player();
        player.AddItem(new Item("note", "Записка ведьмы"));

        Assert.True(player.RemoveItem("note"));

        Assert.False(player.HasItem("note"));
        Assert.Empty(player.Inventory);
    }

    [Fact]
    public void RemoveItem_Missing_ReturnsFalse()
    {
        Assert.False(new Player().RemoveItem("note"));
    }

    [Fact]
    public void HasItem_Missing_ReturnsFalse()
    {
        Assert.False(new Player().HasItem("doll"));
    }

    [Fact]
    public void SetPenalty_Positive_IsStored()
    {
        var player = new Player();

        player.SetPenalty(2);

        Assert.Equal(2, player.Penalty);
    }

    [Fact]
    public void SetPenalty_Negative_Throws()
    {
        var player = new Player();

        Assert.Throws<ArgumentOutOfRangeException>(() => player.SetPenalty(-1));

        Assert.Equal(0, player.Penalty);
    }

    [Fact]
    public void ResetPenalty_ClearsPenalty()
    {
        var player = new Player();
        player.SetPenalty(1);

        player.ResetPenalty();

        Assert.Equal(0, player.Penalty);
    }

    [Fact]
    public void Json_RoundTrip_KeepsStatsItemsAndPenalty()
    {
        var player = TestStory.MakePlayer(2, 1, 0);
        player.AddItem(new Item("rusty_knife", "Ржавый нож"));
        player.AddItem(new Item("doll", "Кукла"));
        player.SetPenalty(1);

        var clone = JsonSerializer.Deserialize<Player>(JsonSerializer.Serialize(player));

        Assert.NotNull(clone);
        Assert.Equal(2, clone!.GetStat(Stat.Strength));
        Assert.Equal(1, clone.GetStat(Stat.Dexterity));
        Assert.Equal(0, clone.GetStat(Stat.Will));
        Assert.Equal(1, clone.Penalty);
        Assert.Equal(2, clone.Inventory.Count);
        Assert.True(clone.HasItem("rusty_knife"));
        Assert.Equal("Кукла", clone.Inventory.First(i => i.Id == "doll").Name);
    }
}
