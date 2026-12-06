using BlackWater.Core.Engine;
using BlackWater.Core.Model;
using BlackWater.Core.Story;
using Xunit;

namespace BlackWater.Tests;

/// <summary>Общие помощники для тестов: загрузка настоящего сюжета, быстрые игра и игрок.</summary>
public static class TestStory
{
    /// <summary>Путь к настоящему story.json, который копируется в папку тестов (см. BlackWater.Tests.csproj).</summary>
    public static string RealStoryPath => Path.Combine(AppContext.BaseDirectory, "Resources", "story.json");

    public static StoryData LoadReal() => StoryLoader.LoadFromFile(RealStoryPath);

    /// <summary>Игрок с распределёнными очками. По умолчанию Сила 2, Ловкость 1, Воля 0.</summary>
    public static Player MakePlayer(int strength = 2, int dexterity = 1, int will = 0)
    {
        var player = new Player();
        player.DistributePoints(strength, dexterity, will);
        return player;
    }

    /// <summary>Новая игра на сюжете с кубиком, выдающим заданные числа по порядку.</summary>
    public static Game NewGame(StoryData story, Player player, params int[] rolls) =>
        new Game(story, new CheckService(new FixedDice(rolls)), new GameState(player, story.StartSceneId));

    /// <summary>Выбирает пункт по тексту: сначала точное совпадение, потом по вхождению.</summary>
    public static TurnResult Pick(this Game game, string text)
    {
        var choices = game.GetAvailableChoices();
        int index = -1;

        for (int i = 0; i < choices.Count; i++)
            if (choices[i] == text) { index = i; break; }

        if (index < 0)
            for (int i = 0; i < choices.Count; i++)
                if (choices[i].Contains(text)) { index = i; break; }

        Assert.True(index >= 0,
            $"Пункт '{text}' не найден в сцене '{game.State.SceneId}'. Доступно: {string.Join(" | ", choices)}");
        return game.Choose(index);
    }

    /// <summary>Последовательно выбирает пункты по тексту.</summary>
    public static void PickAll(this Game game, params string[] texts)
    {
        foreach (var text in texts) game.Pick(text);
    }
}

/// <summary>Временная папка, которая удаляется после теста.</summary>
public sealed class TempDir : IDisposable
{
    public string Root { get; } = Path.Combine(Path.GetTempPath(), "bw_tests_" + Guid.NewGuid().ToString("N"));

    public TempDir() => Directory.CreateDirectory(Root);

    public string FilePath(string name) => Path.Combine(Root, name);

    public void Dispose()
    {
        try { Directory.Delete(Root, recursive: true); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
    }
}
