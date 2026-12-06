using BlackWater.Core.Engine;
using BlackWater.Core.Model;
using Xunit;

namespace BlackWater.Tests.StoryEngine;

public class TurnResultTests
{
    [Fact]
    public void Constructor_WithoutMessages_GivesEmptyList()
    {
        var result = new TurnResult("текст", null, false);

        Assert.Equal("текст", result.Text);
        Assert.Null(result.Check);
        Assert.Empty(result.Messages);
        Assert.False(result.IsFinished);
    }

    [Fact]
    public void Constructor_KeepsAllValues()
    {
        var check = new CheckResult(4, 2, 0, 0, 6);
        var messages = new List<string> { "Получен предмет: Кукла." };

        var result = new TurnResult("текст", check, messages, true);

        Assert.Same(check, result.Check);
        Assert.Equal(messages, result.Messages);
        Assert.True(result.IsFinished);
    }

    [Fact]
    public void Constructor_NullText_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new TurnResult(null!, null, false));
        Assert.Throws<ArgumentNullException>(() => new TurnResult(null!, null, new List<string>(), false));
    }

    [Fact]
    public void Constructor_NullMessages_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new TurnResult("текст", null, null!, false));
    }
}
