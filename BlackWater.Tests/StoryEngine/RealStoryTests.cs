using BlackWater.Core.Engine;
using BlackWater.Core.Model;
using BlackWater.Core.Story;
using Xunit;

namespace BlackWater.Tests.StoryEngine;

/// <summary>
/// Проверки настоящего story.json: файл загружается, а каждая концовка проходима.
/// Игрок: Сила 2, Ловкость 1, Воля 0. Кубик подставляется числами по порядку бросков.
/// </summary>
public class RealStoryTests
{
    private static readonly string[] ToForestWithKnife =
    {
        "Войти в деревню", "Промолчать", "Порыться в поленнице", "Взять ржавый нож", "Идти в лес"
    };

    private static readonly string[] ToForestEmpty =
    {
        "Войти в деревню", "Промолчать", "Идти в лес"
    };

    private static Game Start(params int[] rolls) =>
        TestStory.NewGame(TestStory.LoadReal(), TestStory.MakePlayer(2, 1, 0), rolls);

    // ---- Файл сюжета ----

    [Fact]
    public void StoryFile_Loads_WithStartSceneAndAllScenes()
    {
        var story = TestStory.LoadReal();

        Assert.Equal("intro", story.StartSceneId);
        Assert.Equal(12, story.Scenes.Count);
        Assert.Equal(5, story.Scenes.Count(s => s.IsEnding));
    }

    [Fact]
    public void StoryFile_UsesOnlyKnownItems()
    {
        var known = new HashSet<string> { "rusty_knife", "doll", "note" };
        var story = TestStory.LoadReal();
        var used = new List<string>();

        foreach (var choice in story.Scenes.SelectMany(s => s.Choices))
        {
            used.Add(choice.RequiresItem);
            if (choice.Check is not null) used.Add(choice.Check.BonusItem);

            foreach (var outcome in new[] { choice.OnSuccess, choice.OnFail })
                if (outcome is not null)
                    foreach (var effect in outcome.Effects)
                        if (effect.Type is EffectType.GiveItem or EffectType.RemoveItem)
                            used.Add(effect.Value);
        }

        foreach (var id in used.Where(id => !string.IsNullOrEmpty(id)))
            Assert.Contains(id, known);
    }

    [Fact]
    public void StoryFile_EveryEnding_IsReachable_AndNoDeadEnds()
    {
        var story = TestStory.LoadReal();
        var reachable = new HashSet<string> { story.StartSceneId };
        var queue = new Queue<string>(reachable);

        while (queue.Count > 0)
        {
            var scene = story.GetScene(queue.Dequeue());
            foreach (var choice in scene.Choices)
                foreach (var outcome in new[] { choice.OnSuccess, choice.OnFail })
                    if (outcome is not null && !string.IsNullOrEmpty(outcome.NextScene) && reachable.Add(outcome.NextScene))
                        queue.Enqueue(outcome.NextScene);
        }

        Assert.Equal(story.Scenes.Count, reachable.Count);
    }

    // ---- Прохождение каждой концовки ----

    [Fact]
    public void Ending_Killer()
    {
        var game = Start(5, 3);   // тропа: 1+5=6; удар ножом: 2+3+1=6
        game.PickAll(ToForestWithKnife);
        game.PickAll("Идти по тропе", "Обернуться", "Ударить ржавым ножом", "Убить старосту");

        Assert.Equal("ending_killer", game.State.SceneId);
        Assert.True(game.IsFinished);
    }

    [Fact]
    public void Ending_Truth()
    {
        var game = Start(5, 3);
        game.PickAll(ToForestWithKnife);
        game.PickAll("Идти по тропе", "Обернуться", "Ударить ржавым ножом", "Связать и привести к реке");

        Assert.Equal("ending_truth", game.State.SceneId);
        Assert.True(game.IsFinished);
    }

    [Fact]
    public void Ending_Exile_NeedsTheNote()
    {
        var game = Start(5, 3);
        game.PickAll(ToForestWithKnife);
        game.PickAll("Идти по тропе", "Взять записку", "Обернуться", "Ударить ржавым ножом", "Показать записку жителям");

        Assert.Equal("ending_exile", game.State.SceneId);
        Assert.True(game.IsFinished);
    }

    [Fact]
    public void Ending_BlackSleep_LeavingAfterVictory()
    {
        var game = Start(5, 3);
        game.PickAll(ToForestWithKnife);
        game.PickAll("Идти по тропе", "Обернуться", "Ударить ржавым ножом", "Уйти");

        Assert.Equal("ending_black_sleep", game.State.SceneId);
    }

    [Fact]
    public void Ending_BlackSleep_ThrowingTheDoll()
    {
        var game = Start(5);
        game.PickAll(ToForestEmpty);
        game.PickAll("Поднять куклу", "Идти по тропе", "Обернуться", "Швырнуть куклу");

        Assert.Equal("ending_black_sleep", game.State.SceneId);
    }

    [Fact]
    public void Ending_BlackSleep_FailedAttackWithoutItems()
    {
        var game = Start(5, 1);   // нападение: 2+1=3 < 8
        game.PickAll(ToForestEmpty);
        game.PickAll("Идти по тропе", "Обернуться", "Броситься на старосту");

        Assert.Equal("ending_black_sleep", game.State.SceneId);
    }

    [Fact]
    public void Ending_Death_GivingTheNoteAndFailing()
    {
        var game = Start(5, 1);   // отдать записку: 2+1=3 < 8
        game.PickAll(ToForestEmpty);
        game.PickAll("Идти по тропе", "Взять записку", "Обернуться", "Отдать записку");

        Assert.Equal("ending_death", game.State.SceneId);
        Assert.True(game.IsFinished);
    }

    // ---- Правила сюжета ----

    [Fact]
    public void Village_UsedChoicesDisappear()
    {
        var game = Start();
        game.PickAll("Войти в деревню", "Промолчать");
        Assert.Contains("Порыться в поленнице", game.GetAvailableChoices());
        Assert.DoesNotContain("Взять ржавый нож", game.GetAvailableChoices());

        game.Pick("Порыться в поленнице");

        Assert.DoesNotContain("Порыться в поленнице", game.GetAvailableChoices());
        Assert.Contains("Взять ржавый нож", game.GetAvailableChoices());

        var taken = game.Pick("Взять ржавый нож");

        Assert.True(game.State.Player.HasItem("rusty_knife"));
        Assert.DoesNotContain("Взять ржавый нож", game.GetAvailableChoices());
        Assert.Contains(taken.Messages, m => m.Contains("Ржавый нож"));
    }

    [Fact]
    public void Forest_FailedPath_GivesWoundThatHitsNextCheckOnce()
    {
        var game = Start(1, 3);   // тропа: 1+1=2 — провал, рана; нож: 2+3+1-1=5 — провал
        game.PickAll(ToForestWithKnife);
        game.Pick("Идти по тропе");
        Assert.Equal("hut", game.State.SceneId);
        Assert.Equal(1, game.State.Player.Penalty);

        game.Pick("Обернуться");
        var result = game.Pick("Ударить ржавым ножом");

        Assert.False(result.Check!.Success);
        Assert.Equal(1, result.Check.Penalty);
        Assert.Equal(0, game.State.Player.Penalty);
        Assert.False(game.State.Player.HasItem("rusty_knife"));   // провал забирает нож
        Assert.Equal("hut_fight", game.State.SceneId);
        Assert.DoesNotContain(game.GetAvailableChoices(), c => c.Contains("Ударить ржавым ножом"));
    }

    [Fact]
    public void Resolution_WellQuestion_NeedsTheClueFromTheWell()
    {
        // Колодец удался (Воля 0 + 6 = 6), кукла показана успешно (0 + 5 + 1 = 6).
        var game = Start(6, 5, 5);
        game.PickAll("Войти в деревню", "Промолчать", "Осмотреть колодец", "Идти в лес", "Поднять куклу");
        game.PickAll("Идти по тропе", "Обернуться", "Показать куклу");

        Assert.Equal("resolution", game.State.SceneId);
        Assert.Contains("Спросить про колодец", game.GetAvailableChoices());

        game.Pick("Спросить про колодец");

        Assert.Equal("resolution", game.State.SceneId);
        Assert.DoesNotContain("Спросить про колодец", game.GetAvailableChoices());
    }

    [Fact]
    public void Resolution_WithoutClue_NoWellQuestion()
    {
        var game = Start(1, 5, 3);   // колодец провален
        game.PickAll("Войти в деревню", "Промолчать", "Осмотреть колодец");
        game.PickAll("Порыться в поленнице", "Взять ржавый нож", "Идти в лес", "Идти по тропе", "Обернуться", "Ударить ржавым ножом");

        Assert.Equal("resolution", game.State.SceneId);
        Assert.DoesNotContain("Спросить про колодец", game.GetAvailableChoices());
    }

    [Fact]
    public void Resolution_GivingTheNote_DestroysItAndHidesShowNote()
    {
        var game = Start(5, 6);   // тропа 1+5=6; отдать записку 2+6=8
        game.PickAll(ToForestEmpty);
        game.PickAll("Идти по тропе", "Взять записку", "Обернуться", "Отдать записку");

        Assert.Equal("resolution", game.State.SceneId);
        Assert.False(game.State.Player.HasItem("note"));
        Assert.DoesNotContain("Показать записку жителям", game.GetAvailableChoices());
    }
}
