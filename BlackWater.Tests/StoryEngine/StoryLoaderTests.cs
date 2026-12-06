using BlackWater.Core.Model;
using BlackWater.Core.Story;
using Xunit;

namespace BlackWater.Tests.StoryEngine;

public class StoryLoaderTests
{
    // ---- Помощники для сборки JSON ----

    private static string GoJson(string target = "end") =>
        $$"""{ "text": "ок", "next_scene": "{{target}}" }""";

    private static string ChoiceJson(string onSuccess, string extra = "") =>
        $$"""{ "text": "Пункт", {{extra}} "on_success": {{onSuccess}} }""";

    private static string SceneJson(string id, string choices, bool ending = false)
    {
        string flag = ending ? "true" : "false";
        return $$"""{ "id": "{{id}}", "text": "Текст", "is_ending": {{flag}}, "choices": [ {{choices}} ] }""";
    }

    private static string StoryJson(string scenes, string start = "a") =>
        $$"""{ "start_scene_id": "{{start}}", "scenes": [ {{scenes}} ] }""";

    private static readonly string EndScene = SceneJson("end", "", ending: true);

    private static string ValidScenes => SceneJson("a", ChoiceJson(GoJson())) + "," + EndScene;

    private const string FailOutcome = """ "on_fail": { "text": "нет", "next_scene": "end" }, """;

    public static IEnumerable<object[]> BadStories()
    {
        string check(string stat, string threshold, string bonus = "") =>
            $$"""
            "check": { "stat": "{{stat}}", "threshold": {{threshold}} {{bonus}} },
            """;

        yield return new object[] { "не JSON", "{ это не json" };
        yield return new object[] { "нет сцен", StoryJson("") };
        yield return new object[] { "дубликат Id", StoryJson(
            SceneJson("a", ChoiceJson(GoJson())) + "," + SceneJson("a", ChoiceJson(GoJson())) + "," + EndScene) };
        yield return new object[] { "нет стартовой сцены", StoryJson(ValidScenes, start: "zzz") };
        yield return new object[] { "пустой Id сцены", StoryJson(
            SceneJson("", ChoiceJson(GoJson())) + "," + EndScene, start: "") };
        yield return new object[] { "концовка с пунктами", StoryJson(
            SceneJson("a", ChoiceJson(GoJson()), ending: true) + "," + EndScene) };
        yield return new object[] { "не концовка без пунктов", StoryJson(SceneJson("a", "") + "," + EndScene) };
        yield return new object[] { "пустой текст пункта", StoryJson(
            SceneJson("a", """{ "text": "", "on_success": { "text": "ок", "next_scene": "end" } }""") + "," + EndScene) };
        yield return new object[] { "нет on_success", StoryJson(
            SceneJson("a", """{ "text": "Пункт" }""") + "," + EndScene) };
        yield return new object[] { "проверка без on_fail", StoryJson(
            SceneJson("a", ChoiceJson(GoJson(), check("Will", "6"))) + "," + EndScene) };
        yield return new object[] { "порог 7", StoryJson(
            SceneJson("a", ChoiceJson(GoJson(), check("Will", "7") + FailOutcome)) + "," + EndScene) };
        yield return new object[] { "предмет-бонус без бонуса", StoryJson(
            SceneJson("a", ChoiceJson(GoJson(), check("Will", "6", """, "bonus_item": "doll" """) + FailOutcome)) + "," + EndScene) };
        yield return new object[] { "неизвестная характеристика", StoryJson(
            SceneJson("a", ChoiceJson(GoJson(), check("Luck", "6") + FailOutcome)) + "," + EndScene) };
        yield return new object[] { "переход в несуществующую сцену", StoryJson(
            SceneJson("a", ChoiceJson(GoJson("nowhere"))) + "," + EndScene) };
        yield return new object[] { "нет перехода и stay_in_scene", StoryJson(
            SceneJson("a", ChoiceJson("""{ "text": "ок" }""")) + "," + EndScene) };
        yield return new object[] { "и переход, и stay_in_scene", StoryJson(
            SceneJson("a", ChoiceJson("""{ "text": "ок", "next_scene": "end", "stay_in_scene": true }""")) + "," + EndScene) };
        yield return new object[] { "неизвестный тип эффекта", StoryJson(
            SceneJson("a", ChoiceJson(
                """{ "text": "ок", "next_scene": "end", "effects": [ { "type": "Explode", "value": "x" } ] }""")) + "," + EndScene) };
        yield return new object[] { "пустое значение эффекта", StoryJson(
            SceneJson("a", ChoiceJson(
                """{ "text": "ок", "next_scene": "end", "effects": [ { "type": "SetFlag", "value": "" } ] }""")) + "," + EndScene) };
        yield return new object[] { "помеха не число", StoryJson(
            SceneJson("a", ChoiceJson(
                """{ "text": "ок", "next_scene": "end", "effects": [ { "type": "SetPenalty", "value": "abc" } ] }""")) + "," + EndScene) };
        yield return new object[] { "помеха отрицательная", StoryJson(
            SceneJson("a", ChoiceJson(
                """{ "text": "ок", "next_scene": "end", "effects": [ { "type": "SetPenalty", "value": "-1" } ] }""")) + "," + EndScene) };
    }

    // ---- Корректные сюжеты ----

    [Fact]
    public void Valid_MinimalStory_Loads()
    {
        var story = StoryLoader.LoadFromJson(StoryJson(ValidScenes));

        Assert.Equal("a", story.StartSceneId);
        Assert.Equal(2, story.Scenes.Count);
        Assert.Single(story.GetScene("a").Choices);
        Assert.True(story.GetScene("end").IsEnding);
    }

    [Fact]
    public void Valid_ParsesSnakeCaseFieldsAndEnumsFromStrings()
    {
        string choice = """
            { "text": "Использовать нож",
              "requires_item": "rusty_knife",
              "requires_flag": "f1",
              "hidden_if_flag": "f2",
              "check": { "stat": "Will", "threshold": 8, "bonus_item": "rusty_knife", "bonus": 1 },
              "on_success": { "text": "ок", "next_scene": "end",
                              "effects": [ { "type": "GiveItem", "value": "note" },
                                           { "type": "SetPenalty", "value": "1" } ] },
              "on_fail": { "text": "нет", "stay_in_scene": true } }
            """;

        var story = StoryLoader.LoadFromJson(StoryJson(SceneJson("a", choice) + "," + EndScene));
        var loaded = story.GetScene("a").Choices[0];

        Assert.Equal("rusty_knife", loaded.RequiresItem);
        Assert.Equal("f1", loaded.RequiresFlag);
        Assert.Equal("f2", loaded.HiddenIfFlag);
        Assert.NotNull(loaded.Check);
        Assert.Equal(Stat.Will, loaded.Check!.Stat);
        Assert.Equal(8, loaded.Check.Threshold);
        Assert.Equal("rusty_knife", loaded.Check.BonusItem);
        Assert.Equal(1, loaded.Check.Bonus);
        Assert.Equal(EffectType.GiveItem, loaded.OnSuccess!.Effects[0].Type);
        Assert.Equal("note", loaded.OnSuccess.Effects[0].Value);
        Assert.Equal(EffectType.SetPenalty, loaded.OnSuccess.Effects[1].Type);
        Assert.True(loaded.OnFail!.StayInScene);
    }

    [Fact]
    public void Valid_StayInScene_Loads()
    {
        string stay = """{ "text": "ок", "stay_in_scene": true }""";

        var story = StoryLoader.LoadFromJson(StoryJson(SceneJson("a", ChoiceJson(stay)) + "," + EndScene));

        Assert.True(story.GetScene("a").Choices[0].OnSuccess!.StayInScene);
    }

    [Fact]
    public void Valid_CommentsAndTrailingCommas_AreAllowed()
    {
        string json = """
            {
              // комментарий в сюжете
              "start_scene_id": "a",
              "scenes": [
                { "id": "a", "text": "т", "choices": [ { "text": "п", "on_success": { "text": "ок", "next_scene": "end" }, }, ], },
                { "id": "end", "text": "к", "is_ending": true },
              ],
            }
            """;

        var story = StoryLoader.LoadFromJson(json);

        Assert.Equal(2, story.Scenes.Count);
    }

    [Fact]
    public void Valid_MissingEffectsAndChoices_BecomeEmptyLists()
    {
        var story = StoryLoader.LoadFromJson(StoryJson(ValidScenes));

        Assert.Empty(story.GetScene("a").Choices[0].OnSuccess!.Effects);
        Assert.Empty(story.GetScene("end").Choices);
    }

    // ---- Некорректные сюжеты ----

    [Theory]
    [MemberData(nameof(BadStories))]
    public void Invalid_Story_ThrowsStoryFormatException(string name, string json)
    {
        Assert.True(name.Length > 0);

        Assert.Throws<StoryFormatException>(() => StoryLoader.LoadFromJson(json));
    }

    [Fact]
    public void BrokenLink_MessageNamesTheMissingScene()
    {
        var ex = Assert.Throws<StoryFormatException>(
            () => StoryLoader.LoadFromJson(StoryJson(SceneJson("a", ChoiceJson(GoJson("nowhere"))) + "," + EndScene)));

        Assert.Contains("nowhere", ex.Message);
    }

    // ---- Аргументы и файлы ----

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void LoadFromJson_EmptyText_Throws(string json)
    {
        Assert.ThrowsAny<ArgumentException>(() => StoryLoader.LoadFromJson(json));
    }

    [Fact]
    public void LoadFromFile_EmptyPath_Throws()
    {
        Assert.ThrowsAny<ArgumentException>(() => StoryLoader.LoadFromFile(""));
    }

    [Fact]
    public void LoadFromFile_MissingFile_ThrowsIoException()
    {
        using var dir = new TempDir();

        Assert.ThrowsAny<IOException>(() => StoryLoader.LoadFromFile(dir.FilePath("nope.json")));
    }

    [Fact]
    public void LoadFromFile_ValidFile_Loads()
    {
        using var dir = new TempDir();
        string path = dir.FilePath("story.json");
        File.WriteAllText(path, StoryJson(ValidScenes));

        var story = StoryLoader.LoadFromFile(path);

        Assert.Equal(2, story.Scenes.Count);
    }
}
