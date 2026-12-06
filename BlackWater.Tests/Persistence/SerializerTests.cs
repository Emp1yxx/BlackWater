using System.Text.Json;
using BlackWater.Core.Model;
using BlackWater.Core.Persistence;
using Xunit;

namespace BlackWater.Tests.Persistence;

public class SerializerTests
{
    internal static GameState SampleState()
    {
        var player = TestStory.MakePlayer(2, 1, 0);
        player.AddItem(new Item("rusty_knife", "Ржавый нож"));
        player.AddItem(new Item("doll", "Кукла"));
        player.SetPenalty(1);

        var state = new GameState(player, "forest");
        state.SetFlag("woodpile_searched");
        state.SetFlag("knife_taken");
        state.SetFlag("asked_kids");
        return state;
    }

    internal static void AssertSame(GameState expected, GameState actual)
    {
        Assert.Equal(expected.SceneId, actual.SceneId);
        Assert.Equal(expected.Player.Penalty, actual.Player.Penalty);

        foreach (Stat stat in Enum.GetValues<Stat>())
            Assert.Equal(expected.Player.GetStat(stat), actual.Player.GetStat(stat));

        Assert.Equal(
            expected.Player.Inventory.Select(i => (i.Id, i.Name)).OrderBy(x => x.Id),
            actual.Player.Inventory.Select(i => (i.Id, i.Name)).OrderBy(x => x.Id));
        Assert.Equal(expected.Flags.OrderBy(x => x), actual.Flags.OrderBy(x => x));
    }

    [Fact]
    public void SaveThenLoad_GivesIdenticalState()
    {
        using var dir = new TempDir();
        var serializer = new JsonGameSerializer();
        var state = SampleState();

        serializer.Save(state, dir.FilePath("save.json"));
        var loaded = serializer.Load(dir.FilePath("save.json"));

        AssertSame(state, loaded);
    }

    [Fact]
    public void Save_CreatesMissingDirectory()
    {
        using var dir = new TempDir();
        string path = Path.Combine(dir.Root, "nested", "deeper", "save.json");

        new JsonGameSerializer().Save(SampleState(), path);

        Assert.True(File.Exists(path));
    }

    [Fact]
    public void Save_OverwritesExistingFile_AndLeavesNoTempFile()
    {
        using var dir = new TempDir();
        var serializer = new JsonGameSerializer();
        string path = dir.FilePath("save.json");
        serializer.Save(SampleState(), path);

        var second = SampleState();
        second.MoveToScene("hut");
        serializer.Save(second, path);

        Assert.Equal("hut", serializer.Load(path).SceneId);
        Assert.False(File.Exists(path + ".tmp"));
    }

    [Fact]
    public void Save_WritesReadableRussianText()
    {
        using var dir = new TempDir();
        string path = dir.FilePath("save.json");

        new JsonGameSerializer().Save(SampleState(), path);

        Assert.Contains("Ржавый нож", File.ReadAllText(path));
    }

    [Fact]
    public void Save_InvalidArguments_Throw()
    {
        var serializer = new JsonGameSerializer();

        Assert.Throws<ArgumentNullException>(() => serializer.Save(null!, "x.json"));
        Assert.ThrowsAny<ArgumentException>(() => serializer.Save(SampleState(), ""));
    }

    [Fact]
    public void Load_MissingFile_ThrowsIoException()
    {
        using var dir = new TempDir();

        Assert.ThrowsAny<IOException>(() => new JsonGameSerializer().Load(dir.FilePath("nope.json")));
    }

    [Theory]
    [InlineData("{{{ это не json")]
    [InlineData("")]
    public void Load_BrokenJson_ThrowsJsonException(string content)
    {
        using var dir = new TempDir();
        File.WriteAllText(dir.FilePath("save.json"), content);

        Assert.ThrowsAny<JsonException>(() => new JsonGameSerializer().Load(dir.FilePath("save.json")));
    }

    [Fact]
    public void Load_NullDocument_ThrowsInvalidData()
    {
        using var dir = new TempDir();
        File.WriteAllText(dir.FilePath("save.json"), "null");

        Assert.Throws<InvalidDataException>(() => new JsonGameSerializer().Load(dir.FilePath("save.json")));
    }

    [Fact]
    public void Load_EmptyPath_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => new JsonGameSerializer().Load(""));
    }
}
