using System.Text.Json;
using BlackWater.Core.Model;
using Xunit;

namespace BlackWater.Tests.Model;

public class GameStateTests
{
    [Fact]
    public void Constructor_SetsPlayerAndScene()
    {
        var player = TestStory.MakePlayer();

        var state = new GameState(player, "intro");

        Assert.Same(player, state.Player);
        Assert.Equal("intro", state.SceneId);
        Assert.Empty(state.Flags);
    }

    [Fact]
    public void Constructor_NullPlayer_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new GameState(null!, "intro"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyScene_Throws(string scene)
    {
        Assert.ThrowsAny<ArgumentException>(() => new GameState(new Player(), scene));
    }

    [Fact]
    public void DefaultConstructor_CreatesUsableState()
    {
        var state = new GameState();

        Assert.NotNull(state.Player);
        Assert.NotNull(state.Flags);
        Assert.Equal(string.Empty, state.SceneId);
    }

    [Fact]
    public void SetFlag_ThenHasFlag_IsTrue()
    {
        var state = new GameState(new Player(), "a");

        state.SetFlag("woodpile_searched");

        Assert.True(state.HasFlag("woodpile_searched"));
        Assert.False(state.HasFlag("other"));
    }

    [Fact]
    public void SetFlag_Twice_KeepsOneFlag()
    {
        var state = new GameState(new Player(), "a");

        state.SetFlag("f");
        state.SetFlag("f");

        Assert.Single(state.Flags);
    }

    [Fact]
    public void RemoveFlag_RemovesIt()
    {
        var state = new GameState(new Player(), "a");
        state.SetFlag("f");

        state.RemoveFlag("f");

        Assert.False(state.HasFlag("f"));
    }

    [Fact]
    public void Flags_NullOrEmptyName_Throws()
    {
        var state = new GameState(new Player(), "a");

        Assert.ThrowsAny<ArgumentException>(() => state.HasFlag(null!));
        Assert.ThrowsAny<ArgumentException>(() => state.HasFlag(""));
        Assert.ThrowsAny<ArgumentException>(() => state.SetFlag(null!));
        Assert.ThrowsAny<ArgumentException>(() => state.SetFlag("  "));
    }

    [Fact]
    public void MoveToScene_ChangesScene()
    {
        var state = new GameState(new Player(), "a");

        state.MoveToScene("b");

        Assert.Equal("b", state.SceneId);
    }

    [Fact]
    public void MoveToScene_EmptyId_ThrowsAndKeepsScene()
    {
        var state = new GameState(new Player(), "a");

        Assert.ThrowsAny<ArgumentException>(() => state.MoveToScene(""));
        Assert.ThrowsAny<ArgumentException>(() => state.MoveToScene(null!));

        Assert.Equal("a", state.SceneId);
    }

    [Fact]
    public void Json_RoundTrip_KeepsEverything()
    {
        var player = TestStory.MakePlayer(2, 1, 0);
        player.AddItem(new Item("rusty_knife", "Ржавый нож"));
        player.AddItem(new Item("doll", "Кукла"));
        player.SetPenalty(1);
        var state = new GameState(player, "forest");
        state.SetFlag("woodpile_searched");
        state.SetFlag("knife_taken");
        state.SetFlag("asked_kids");

        var clone = JsonSerializer.Deserialize<GameState>(JsonSerializer.Serialize(state));

        Assert.NotNull(clone);
        Assert.Equal("forest", clone!.SceneId);
        Assert.Equal(2, clone.Player.GetStat(Stat.Strength));
        Assert.Equal(1, clone.Player.GetStat(Stat.Dexterity));
        Assert.Equal(0, clone.Player.GetStat(Stat.Will));
        Assert.Equal(1, clone.Player.Penalty);
        Assert.Equal(new[] { "doll", "rusty_knife" }, clone.Player.Inventory.Select(i => i.Id).OrderBy(x => x));
        Assert.Equal("Ржавый нож", clone.Player.Inventory.First(i => i.Id == "rusty_knife").Name);
        Assert.Equal(new[] { "asked_kids", "knife_taken", "woodpile_searched" }, clone.Flags.OrderBy(x => x));
    }
}
