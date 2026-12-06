using System.Text.Json;
using BlackWater.Core.Model;
using Xunit;

namespace BlackWater.Tests.Model;

public class ItemTests
{
    [Fact]
    public void Constructor_SetsIdAndName()
    {
        var item = new Item("rusty_knife", "Ржавый нож");

        Assert.Equal("rusty_knife", item.Id);
        Assert.Equal("Ржавый нож", item.Name);
    }

    [Fact]
    public void DefaultConstructor_GivesEmptyStrings()
    {
        var item = new Item();

        Assert.Equal(string.Empty, item.Id);
        Assert.Equal(string.Empty, item.Name);
    }

    [Fact]
    public void Json_RoundTrip_KeepsIdAndName()
    {
        var item = new Item("doll", "Кукла");

        var clone = JsonSerializer.Deserialize<Item>(JsonSerializer.Serialize(item));

        Assert.NotNull(clone);
        Assert.Equal("doll", clone!.Id);
        Assert.Equal("Кукла", clone.Name);
    }
}
