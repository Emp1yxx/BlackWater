using System.Text.Json;
using System.Text.Json.Serialization;

namespace BlackWater.Core.Story;

/// <summary>
/// Загружает сюжет из JSON и проверяет его целостность: ссылки между сценами,
/// обязательные поля, допустимые пороги проверок и эффекты.
/// </summary>
public static class StoryLoader
{
    private const int SimpleThreshold = 6;
    private const int DangerousThreshold = 8;

    private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>Читает файл сюжета и возвращает проверенный <see cref="StoryData"/>.</summary>
    /// <param name="path">Путь к файлу story.json.</param>
    /// <exception cref="ArgumentException">Путь пустой.</exception>
    /// <exception cref="IOException">Файл не найден или недоступен.</exception>
    /// <exception cref="StoryFormatException">Содержимое файла не соответствует формату сюжета.</exception>
    public static StoryData LoadFromFile(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        string json = File.ReadAllText(path);
        return LoadFromJson(json);
    }

    /// <summary>Разбирает JSON-текст сюжета и возвращает проверенный <see cref="StoryData"/>.</summary>
    /// <param name="json">Содержимое файла сюжета.</param>
    /// <exception cref="ArgumentException">Текст пустой.</exception>
    /// <exception cref="StoryFormatException">JSON повреждён или сюжет нарушает правила формата.</exception>
    public static StoryData LoadFromJson(string json)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(json);

        StoryData? story;
        try
        {
            story = JsonSerializer.Deserialize<StoryData>(json, _options);
        }
        catch (JsonException ex)
        {
            throw new StoryFormatException($"Не удалось разобрать JSON сюжета: {ex.Message}", ex);
        }

        if (story is null) throw new StoryFormatException("Файл сюжета пуст.");

        Validate(story);
        return story;
    }

    private static void Validate(StoryData story)
    {
        story.Scenes ??= new List<Scene>();
        if (story.Scenes.Count == 0) throw new StoryFormatException("В сюжете нет ни одной сцены.");

        var ids = new HashSet<string>();
        foreach (var scene in story.Scenes)
        {
            if (scene is null) throw new StoryFormatException("В списке сцен есть пустая запись.");
            if (string.IsNullOrWhiteSpace(scene.Id)) throw new StoryFormatException("Найдена сцена без идентификатора.");
            if (!ids.Add(scene.Id)) throw new StoryFormatException($"Сцена '{scene.Id}' встречается в сюжете дважды.");
        }

        if (string.IsNullOrWhiteSpace(story.StartSceneId))
            throw new StoryFormatException("Не указана стартовая сцена.");
        if (!ids.Contains(story.StartSceneId))
            throw new StoryFormatException($"Стартовая сцена '{story.StartSceneId}' не найдена.");

        foreach (var scene in story.Scenes) ValidateScene(scene, ids);
    }

    private static void ValidateScene(Scene scene, HashSet<string> ids)
    {
        scene.Choices ??= new List<Choice>();

        if (scene.IsEnding && scene.Choices.Count > 0)
            throw new StoryFormatException($"Сцена '{scene.Id}' помечена как концовка, но содержит пункты выбора.");
        if (!scene.IsEnding && scene.Choices.Count == 0)
            throw new StoryFormatException($"Сцена '{scene.Id}' не концовка и не содержит пунктов выбора: игрок застрянет.");

        for (int i = 0; i < scene.Choices.Count; i++)
        {
            var choice = scene.Choices[i];
            string location = $"Сцена '{scene.Id}', пункт {i + 1}";

            if (choice is null) throw new StoryFormatException($"{location}: пустая запись.");
            ValidateChoice(choice, location, ids);
        }
    }

    private static void ValidateChoice(Choice choice, string location, HashSet<string> ids)
    {
        if (string.IsNullOrWhiteSpace(choice.Text))
            throw new StoryFormatException($"{location}: у пункта нет текста.");

        location = $"{location} ('{choice.Text}')";

        if (choice.OnSuccess is null)
            throw new StoryFormatException($"{location}: не задан исход успеха.");
        ValidateOutcome(choice.OnSuccess, $"{location}, исход успеха", ids);

        if (choice.Check is not null)
        {
            ValidateCheck(choice.Check, location);

            if (choice.OnFail is null)
                throw new StoryFormatException($"{location}: у проверки не задан исход провала.");
            ValidateOutcome(choice.OnFail, $"{location}, исход провала", ids);
        }
    }

    private static void ValidateCheck(CheckInfo check, string location)
    {
        if (!Enum.IsDefined(check.Stat))
            throw new StoryFormatException($"{location}: неизвестная характеристика проверки.");

        if (check.Threshold != SimpleThreshold && check.Threshold != DangerousThreshold)
            throw new StoryFormatException(
                $"{location}: порог проверки должен быть {SimpleThreshold} или {DangerousThreshold}, указано {check.Threshold}.");

        if (check.Bonus < 0)
            throw new StoryFormatException($"{location}: бонус проверки не может быть отрицательным.");

        if (!string.IsNullOrWhiteSpace(check.BonusItem) && check.Bonus == 0)
            throw new StoryFormatException($"{location}: указан предмет-бонус '{check.BonusItem}', но бонус равен нулю.");
    }

    private static void ValidateOutcome(Outcome outcome, string location, HashSet<string> ids)
    {
        outcome.Effects ??= new List<Effect>();

        for (int i = 0; i < outcome.Effects.Count; i++)
        {
            var effect = outcome.Effects[i];
            string effectLocation = $"{location}, эффект {i + 1}";

            if (effect is null) throw new StoryFormatException($"{effectLocation}: пустая запись.");
            if (!Enum.IsDefined(effect.Type)) throw new StoryFormatException($"{effectLocation}: неизвестный тип эффекта.");
            if (string.IsNullOrWhiteSpace(effect.Value)) throw new StoryFormatException($"{effectLocation}: не задано значение.");

            if (effect.Type == EffectType.SetPenalty && (!int.TryParse(effect.Value, out int penalty) || penalty < 0))
                throw new StoryFormatException($"{effectLocation}: помеха должна быть неотрицательным целым числом, указано '{effect.Value}'.");
        }

        bool hasNext = !string.IsNullOrWhiteSpace(outcome.NextScene);

        if (outcome.StayInScene && hasNext)
            throw new StoryFormatException($"{location}: указаны и переход, и «остаться в сцене».");
        if (!outcome.StayInScene && !hasNext)
            throw new StoryFormatException($"{location}: не указан ни переход, ни «остаться в сцене».");
        if (hasNext && !ids.Contains(outcome.NextScene))
            throw new StoryFormatException($"{location}: переход в несуществующую сцену '{outcome.NextScene}'.");
    }
}