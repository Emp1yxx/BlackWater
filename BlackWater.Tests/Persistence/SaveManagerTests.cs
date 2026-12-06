using BlackWater.Core.Persistence;
using Xunit;

namespace BlackWater.Tests.Persistence;

public class SaveManagerTests
{
    private static SaveManager Manager(TempDir dir) =>
        new SaveManager(new JsonGameSerializer(), dir.FilePath("save.json"));

    [Fact]
    public void Constructor_InvalidArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new SaveManager(null!, "save.json"));
        Assert.ThrowsAny<ArgumentException>(() => new SaveManager(new JsonGameSerializer(), ""));
    }

    [Fact]
    public void HasSave_FalseBeforeSave_TrueAfter()
    {
        using var dir = new TempDir();
        var manager = Manager(dir);
        Assert.False(manager.HasSave);

        manager.Save(SerializerTests.SampleState());

        Assert.True(manager.HasSave);
    }

    [Fact]
    public void TryLoad_AfterSave_ReturnsSameState()
    {
        using var dir = new TempDir();
        var manager = Manager(dir);
        var state = SerializerTests.SampleState();
        manager.Save(state);

        var loaded = manager.TryLoad(out string? error);

        Assert.Null(error);
        Assert.NotNull(loaded);
        SerializerTests.AssertSame(state, loaded!);
    }

    [Fact]
    public void TryLoad_NoFile_ReturnsNullWithError()
    {
        using var dir = new TempDir();

        var loaded = Manager(dir).TryLoad(out string? error);

        Assert.Null(loaded);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Theory]
    [InlineData("{{{ это не json")]
    [InlineData("")]
    [InlineData("null")]
    [InlineData("""{ "Player": null, "SceneId": "a", "Flags": [] }""")]
    [InlineData("""{ "Player": {}, "SceneId": "", "Flags": [] }""")]
    public void TryLoad_DamagedFile_ReturnsNullWithErrorAndDoesNotThrow(string content)
    {
        using var dir = new TempDir();
        File.WriteAllText(dir.FilePath("save.json"), content);

        var loaded = Manager(dir).TryLoad(out string? error);

        Assert.Null(loaded);
        Assert.False(string.IsNullOrWhiteSpace(error));
    }

    [Fact]
    public void Save_Twice_KeepsLatestState()
    {
        using var dir = new TempDir();
        var manager = Manager(dir);
        var state = SerializerTests.SampleState();
        manager.Save(state);

        state.MoveToScene("hut");
        manager.Save(state);

        Assert.Equal("hut", manager.TryLoad(out _)!.SceneId);
    }

    [Fact]
    public void Save_NullState_Throws()
    {
        using var dir = new TempDir();

        Assert.Throws<ArgumentNullException>(() => Manager(dir).Save(null!));
    }

    [Fact]
    public void Delete_RemovesSave_AndIsSafeWithoutOne()
    {
        using var dir = new TempDir();
        var manager = Manager(dir);

        manager.Delete();   // файла нет — не должно падать
        manager.Save(SerializerTests.SampleState());
        manager.Delete();

        Assert.False(manager.HasSave);
    }
}
