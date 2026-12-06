using BlackWater.Core.Engine;
using BlackWater.Core.Model;
using BlackWater.Core.Story;
using Xunit;

namespace BlackWater.Tests.StoryEngine;

/// <summary>Проверки движка на маленьком сюжете, собранном прямо в тесте.</summary>
public class GameTests
{
    // ---- Сюжет для тестов: сцена "a" со всеми видами пунктов, концовки "b", "win", "lose" ----

    private static Effect E(EffectType type, string value) => new Effect { Type = type, Value = value };

    private static Outcome Go(string next, params Effect[] effects) =>
        new Outcome { Text = "ок", NextScene = next, Effects = effects.ToList() };

    private static Outcome Stay(params Effect[] effects) =>
        new Outcome { Text = "на месте", StayInScene = true, Effects = effects.ToList() };

    private static Choice Simple(string text, Outcome onSuccess, string item = "", string flag = "", string hiddenFlag = "") =>
        new Choice { Text = text, OnSuccess = onSuccess, RequiresItem = item, RequiresFlag = flag, HiddenIfFlag = hiddenFlag };

    private static StoryData TinyStory() => new StoryData
    {
        StartSceneId = "a",
        Scenes = new List<Scene>
        {
            new Scene
            {
                Id = "a",
                Text = "Сцена A",
                Choices = new List<Choice>
                {
                    Simple("Просто идти", Go("b")),
                    Simple("Нужен нож", Go("b"), item: "rusty_knife"),
                    Simple("Нужен флаг", Go("b"), flag: "f"),
                    Simple("Скрыть флагом", Go("b"), hiddenFlag: "h"),
                    new Choice
                    {
                        Text = "Испытание",
                        Check = new CheckInfo { Stat = Stat.Strength, Threshold = 6, BonusItem = "rusty_knife", Bonus = 1 },
                        OnSuccess = Go("win"),
                        OnFail = Go("lose")
                    },
                    Simple("Выдать нож", Stay(E(EffectType.GiveItem, "rusty_knife"), E(EffectType.SetFlag, "got"))),
                    Simple("Рана", Stay(E(EffectType.SetPenalty, "1"))),
                    Simple("Забрать нож", Stay(E(EffectType.RemoveItem, "rusty_knife"))),
                    Simple("Выдать неизвестное", Stay(E(EffectType.GiveItem, "ghost"))),
                    new Choice
                    {
                        Text = "Испытание с раной",
                        Check = new CheckInfo { Stat = Stat.Strength, Threshold = 6 },
                        OnSuccess = Go("win"),
                        OnFail = Go("lose", E(EffectType.SetPenalty, "1"))
                    }
                }
            },
            new Scene { Id = "b", Text = "Сцена B", IsEnding = true },
            new Scene { Id = "win", Text = "Победа", IsEnding = true },
            new Scene { Id = "lose", Text = "Поражение", IsEnding = true }
        }
    };

    private static Game Make(Player player, params int[] rolls) =>
        new Game(TinyStory(), new CheckService(new FixedDice(rolls)), new GameState(player, "a"));

    private static Game Make(params int[] rolls) => Make(TestStory.MakePlayer(), rolls);

    // ---- Конструктор ----

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        var story = TinyStory();
        var checks = new CheckService(new FixedDice());
        var state = new GameState(new Player(), "a");

        Assert.Throws<ArgumentNullException>(() => new Game(null!, checks, state));
        Assert.Throws<ArgumentNullException>(() => new Game(story, null!, state));
        Assert.Throws<ArgumentNullException>(() => new Game(story, checks, null!));
    }

    [Fact]
    public void Constructor_SceneMissingInStory_Throws()
    {
        var state = new GameState(new Player(), "zzz");

        Assert.Throws<InvalidOperationException>(
            () => new Game(TinyStory(), new CheckService(new FixedDice()), state));
    }

    // ---- Текст и конец игры ----

    [Fact]
    public void CurrentText_IsTextOfCurrentScene()
    {
        Assert.Equal("Сцена A", Make().CurrentText);
    }

    [Fact]
    public void IsFinished_FalseInNormalScene_TrueInEnding()
    {
        var game = Make();
        Assert.False(game.IsFinished);

        game.Pick("Просто идти");

        Assert.True(game.IsFinished);
        Assert.Equal("Сцена B", game.CurrentText);
        Assert.Empty(game.GetAvailableChoices());
    }

    // ---- Видимость пунктов ----

    [Fact]
    public void Choices_RequiresItem_HiddenWithoutItemVisibleWith()
    {
        var game = Make();
        Assert.DoesNotContain("Нужен нож", game.GetAvailableChoices());

        var withKnife = TestStory.MakePlayer();
        withKnife.AddItem(new Item("rusty_knife", "Ржавый нож"));

        Assert.Contains("Нужен нож", Make(withKnife).GetAvailableChoices());
    }

    [Fact]
    public void Choices_RequiresFlag_VisibleOnlyAfterFlagIsSet()
    {
        var game = Make();
        Assert.DoesNotContain("Нужен флаг", game.GetAvailableChoices());

        game.State.SetFlag("f");

        Assert.Contains("Нужен флаг", game.GetAvailableChoices());
    }

    [Fact]
    public void Choices_HiddenIfFlag_DisappearsAfterFlagIsSet()
    {
        var game = Make();
        Assert.Contains("Скрыть флагом", game.GetAvailableChoices());

        game.State.SetFlag("h");

        Assert.DoesNotContain("Скрыть флагом", game.GetAvailableChoices());
    }

    [Fact]
    public void Choices_KeepOrderAndAreStableBetweenCalls()
    {
        var game = Make();

        var first = game.GetAvailableChoices().ToList();
        var second = game.GetAvailableChoices().ToList();

        Assert.Equal(first, second);
        Assert.Equal("Просто идти", first[0]);
    }

    // ---- Выбор без проверки ----

    [Fact]
    public void Choose_WithoutCheck_MovesToNextScene()
    {
        var game = Make();

        var result = game.Pick("Просто идти");

        Assert.Equal("b", game.State.SceneId);
        Assert.Equal("ок", result.Text);
        Assert.Null(result.Check);
        Assert.True(result.IsFinished);
    }

    [Fact]
    public void Choose_StayInScene_KeepsSceneButAppliesEffects()
    {
        var game = Make();

        var result = game.Pick("Рана");

        Assert.Equal("a", game.State.SceneId);
        Assert.False(result.IsFinished);
        Assert.Equal(1, game.State.Player.Penalty);
    }

    [Fact]
    public void Choose_IndexIsCountedInVisibleChoicesOnly()
    {
        var game = Make(4);
        game.State.SetFlag("h");   // пункт «Скрыть флагом» исчезает

        // Видимые: 0 «Просто идти», 1 «Испытание». Без скрытия индекс 1 был бы «Скрыть флагом».
        var result = game.Choose(1);

        Assert.NotNull(result.Check);
        Assert.Equal("win", game.State.SceneId);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(99)]
    public void Choose_IndexOutOfRange_ThrowsAndKeepsState(int index)
    {
        var game = Make();

        Assert.Throws<ArgumentOutOfRangeException>(() => game.Choose(index));

        Assert.Equal("a", game.State.SceneId);
    }

    [Fact]
    public void Choose_AfterEnding_Throws()
    {
        var game = Make();
        game.Pick("Просто идти");

        Assert.Throws<InvalidOperationException>(() => game.Choose(0));
    }

    // ---- Проверки ----

    [Fact]
    public void Check_Success_GoesToOnSuccess()
    {
        var game = Make(4);   // Сила 2 + 4 = 6

        var result = game.Pick("Испытание");

        Assert.Equal("win", game.State.SceneId);
        Assert.NotNull(result.Check);
        Assert.True(result.Check!.Success);
        Assert.Equal(6, result.Check.Total);
        Assert.True(result.IsFinished);
    }

    [Fact]
    public void Check_Failure_GoesToOnFail()
    {
        var game = Make(3);   // 2 + 3 = 5

        var result = game.Pick("Испытание");

        Assert.Equal("lose", game.State.SceneId);
        Assert.False(result.Check!.Success);
    }

    [Fact]
    public void Check_BonusItem_AddsBonusOnlyWhenPlayerHasIt()
    {
        var withoutKnife = Make(3);
        withoutKnife.Pick("Испытание");
        Assert.Equal("lose", withoutKnife.State.SceneId);          // 2 + 3 = 5

        var player = TestStory.MakePlayer();
        player.AddItem(new Item("rusty_knife", "Ржавый нож"));
        var withKnife = Make(player, 3);
        var result = withKnife.Pick("Испытание");

        Assert.Equal("win", withKnife.State.SceneId);              // 2 + 3 + 1 = 6
        Assert.Equal(1, result.Check!.Bonus);
    }

    [Fact]
    public void Check_UsesPenaltyFromEarlierEffect_ThenResetsIt()
    {
        var game = Make(4);
        game.Pick("Рана");                                         // помеха 1

        var result = game.Pick("Испытание");                       // 2 + 4 - 1 = 5

        Assert.False(result.Check!.Success);
        Assert.Equal(1, result.Check.Penalty);
        Assert.Equal(0, game.State.Player.Penalty);
    }

    [Fact]
    public void Check_PenaltySetByOutcomeEffect_IsNotConsumedByTheSameCheck()
    {
        var game = Make(1);   // провал: 2 + 1 = 3, исход ставит помеху 1

        var result = game.Pick("Испытание с раной");

        Assert.False(result.Check!.Success);
        Assert.Equal(0, result.Check.Penalty);                     // в проверке помехи ещё не было
        Assert.Equal(1, game.State.Player.Penalty);                // а после неё — уже есть
    }

    // ---- Эффекты ----

    [Fact]
    public void Effect_GiveItem_AddsItemWithNameAndReportsIt()
    {
        var game = Make();

        var result = game.Pick("Выдать нож");

        Assert.True(game.State.Player.HasItem("rusty_knife"));
        Assert.Equal("Ржавый нож", game.State.Player.Inventory.Single().Name);
        Assert.Contains(result.Messages, m => m.Contains("Ржавый нож"));
        Assert.True(game.State.HasFlag("got"));
    }

    [Fact]
    public void Effect_GiveItem_WhenInventoryFull_DoesNotAddAndSaysSo()
    {
        var player = TestStory.MakePlayer();
        player.AddItem(new Item("x1", "X1"));
        player.AddItem(new Item("x2", "X2"));
        player.AddItem(new Item("x3", "X3"));
        var game = Make(player);

        var result = game.Pick("Выдать нож");

        Assert.False(player.HasItem("rusty_knife"));
        Assert.Contains(result.Messages, m => m.Contains("полон"));
    }

    [Fact]
    public void Effect_GiveItem_WhenAlreadyOwned_SaysAlreadyHave()
    {
        var game = Make();
        game.Pick("Выдать нож");

        var second = game.Pick("Выдать нож");

        Assert.Single(game.State.Player.Inventory);
        Assert.Contains(second.Messages, m => m.Contains("уже есть"));
    }

    [Fact]
    public void Effect_RemoveItem_TakesItemAway()
    {
        var game = Make();
        game.Pick("Выдать нож");

        game.Pick("Забрать нож");

        Assert.False(game.State.Player.HasItem("rusty_knife"));
    }

    [Fact]
    public void Effect_GiveUnknownItem_Throws()
    {
        var game = Make();

        Assert.Throws<InvalidOperationException>(() => game.Pick("Выдать неизвестное"));
    }

    [Fact]
    public void Effect_SetFlag_SetsTheFlag()
    {
        var game = Make();
        Assert.False(game.State.HasFlag("got"));

        game.Pick("Выдать нож");   // исход ставит флаг "got" вместе с выдачей ножа

        Assert.True(game.State.HasFlag("got"));
    }
}
