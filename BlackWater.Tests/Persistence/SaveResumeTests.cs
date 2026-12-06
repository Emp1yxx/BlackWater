using BlackWater.Core.Engine;
using BlackWater.Core.Model;
using BlackWater.Core.Persistence;
using Xunit;

namespace BlackWater.Tests.Persistence;

/// <summary>
/// Главное требование задания: закрыть программу с сохранением и запустить её из сохранённого состояния.
/// Здесь «закрытие» это сохранение в файл и создание новой игры из загруженного состояния.
/// </summary>
public class SaveResumeTests
{
    private static readonly string[] ToForestWithKnife =
    {
        "Войти в деревню", "Промолчать", "Порыться в поленнице", "Взять ржавый нож", "Идти в лес"
    };

    [Fact]
    public void Resume_FromForest_KeepsSceneTextChoicesAndInventory()
    {
        using var dir = new TempDir();
        var story = TestStory.LoadReal();
        var manager = new SaveManager(new JsonGameSerializer(), dir.FilePath("save.json"));

        var first = TestStory.NewGame(story, TestStory.MakePlayer(), 5, 3);
        first.PickAll(ToForestWithKnife);
        string textBefore = first.CurrentText;
        var choicesBefore = first.GetAvailableChoices().ToList();
        manager.Save(first.State);

        // «Новый запуск программы»: состояние берётся только из файла.
        var loaded = manager.TryLoad(out string? error);
        Assert.Null(error);
        var second = new Game(story, new CheckService(new FixedDice(5, 3)), loaded!);

        Assert.Equal("forest", second.State.SceneId);
        Assert.Equal(textBefore, second.CurrentText);
        Assert.Equal(choicesBefore, second.GetAvailableChoices().ToList());
        Assert.True(second.State.Player.HasItem("rusty_knife"));
        Assert.True(second.State.HasFlag("knife_taken"));

        // И игру можно пройти до конца с того же места.
        second.PickAll("Идти по тропе", "Обернуться", "Ударить ржавым ножом", "Убить старосту");
        Assert.Equal("ending_killer", second.State.SceneId);
        Assert.True(second.IsFinished);
    }

    [Fact]
    public void Resume_KeepsPenalty_AndItStillAppliesToNextCheck()
    {
        using var dir = new TempDir();
        var story = TestStory.LoadReal();
        var manager = new SaveManager(new JsonGameSerializer(), dir.FilePath("save.json"));

        var first = TestStory.NewGame(story, TestStory.MakePlayer(), 1);   // тропа провалена, рана
        first.PickAll(ToForestWithKnife);
        first.Pick("Идти по тропе");
        Assert.Equal(1, first.State.Player.Penalty);
        manager.Save(first.State);

        var second = new Game(story, new CheckService(new FixedDice(3)), manager.TryLoad(out _)!);
        Assert.Equal(1, second.State.Player.Penalty);

        second.Pick("Обернуться");
        var result = second.Pick("Ударить ржавым ножом");   // 2 + 3 + 1 - 1 = 5 < 6

        Assert.Equal(1, result.Check!.Penalty);
        Assert.False(result.Check.Success);
    }

    [Fact]
    public void Resume_AfterCharacterCreation_KeepsStatsAtStartScene()
    {
        using var dir = new TempDir();
        var story = TestStory.LoadReal();
        var manager = new SaveManager(new JsonGameSerializer(), dir.FilePath("save.json"));

        var first = TestStory.NewGame(story, TestStory.MakePlayer(1, 0, 2));
        manager.Save(first.State);

        var loaded = manager.TryLoad(out _)!;

        Assert.Equal("intro", loaded.SceneId);
        Assert.Equal(1, loaded.Player.GetStat(Stat.Strength));
        Assert.Equal(0, loaded.Player.GetStat(Stat.Dexterity));
        Assert.Equal(2, loaded.Player.GetStat(Stat.Will));
    }

    [Fact]
    public void Resume_SaveFromAnotherStory_IsRejectedByGame()
    {
        using var dir = new TempDir();
        var story = TestStory.LoadReal();
        var manager = new SaveManager(new JsonGameSerializer(), dir.FilePath("save.json"));
        var state = new GameState(TestStory.MakePlayer(), "scene_that_was_removed");
        manager.Save(state);

        var loaded = manager.TryLoad(out _)!;

        Assert.Throws<InvalidOperationException>(
            () => new Game(story, new CheckService(new FixedDice()), loaded));
    }
}
