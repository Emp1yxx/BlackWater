using BlackWater.Core.Story;
using Xunit;

namespace BlackWater.Tests.StoryEngine;

public class StoryDataTests
{
    private static StoryData TwoScenes() => new StoryData
    {
        StartSceneId = "a",
        Scenes = new List<Scene>
        {
            new Scene { Id = "a", Text = "Первая" },
            new Scene { Id = "b", Text = "Вторая" }
        }
    };

    [Fact]
    public void GetScene_Existing_ReturnsIt()
    {
        var scene = TwoScenes().GetScene("b");

        Assert.Equal("b", scene.Id);
        Assert.Equal("Вторая", scene.Text);
    }

    [Fact]
    public void GetScene_Missing_ThrowsKeyNotFound()
    {
        Assert.Throws<KeyNotFoundException>(() => TwoScenes().GetScene("zzz"));
    }

    [Fact]
    public void HasScene_ReportsPresence()
    {
        var story = TwoScenes();

        Assert.True(story.HasScene("a"));
        Assert.False(story.HasScene("zzz"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void EmptyId_Throws(string id)
    {
        var story = TwoScenes();

        Assert.ThrowsAny<ArgumentException>(() => story.GetScene(id));
        Assert.ThrowsAny<ArgumentException>(() => story.HasScene(id));
    }

    [Fact]
    public void NullId_Throws()
    {
        var story = TwoScenes();

        Assert.ThrowsAny<ArgumentException>(() => story.GetScene(null!));
        Assert.ThrowsAny<ArgumentException>(() => story.HasScene(null!));
    }

    [Fact]
    public void DuplicateSceneIds_ThrowOnFirstLookup()
    {
        var story = new StoryData
        {
            Scenes = new List<Scene>
            {
                new Scene { Id = "a", Text = "1" },
                new Scene { Id = "a", Text = "2" }
            }
        };

        Assert.Throws<InvalidOperationException>(() => story.GetScene("a"));
    }

    [Fact]
    public void NewObjects_HaveEmptyCollectionsAndStrings()
    {
        Assert.Empty(new StoryData().Scenes);
        Assert.Empty(new Scene().Choices);
        Assert.Empty(new Outcome().Effects);
        Assert.Equal(string.Empty, new CheckInfo().BonusItem);
        Assert.Equal(string.Empty, new Choice().RequiresItem);
        Assert.Equal(string.Empty, new Choice().RequiresFlag);
        Assert.Equal(string.Empty, new Choice().HiddenIfFlag);
        Assert.Equal(string.Empty, new Effect().Value);
    }
}
