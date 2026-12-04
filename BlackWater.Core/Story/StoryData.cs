namespace BlackWater.Core.Story;

/// <summary> Весь сюжет: стартовая сцена и список сцен, читаемый из story.json. </summary>
public class StoryData
{
    /// <summary> Идентификатор сцены, с которой начинается новая игра.</summary>
    public string StartSceneId { get; set; } = string.Empty;

    /// <summary> Все сцены сюжета.</summary>
    public List<Scene> Scenes { get; set; } = new List<Scene>();

    private Dictionary<string, Scene>? _scenesById;

    private Dictionary<string, Scene> ScenesById => _scenesById ??= BuildIndex();

    /// <summary> Создаёт пустой сюжет для десериализации.</summary>
    public StoryData()
    {
    }

    /// <summary>Возвращает сцену по идентификатору.</summary>
    /// <param name="id">Идентификатор сцены.</param>
    /// <exception cref="ArgumentException">Идентификатор пустой.</exception>
    /// <exception cref="KeyNotFoundException">Сцены с таким идентификатором нет.</exception>
    /// <exception cref="InvalidOperationException">В сюжете есть сцены с одинаковым идентификатором.</exception>
    /// <remarks>
    /// Словарь сцен строится при первом обращении. Список <see cref="Scenes"/>
    /// после этого менять нельзя: изменения в словарь не попадут.
    /// </remarks>
    public Scene GetScene(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        if (ScenesById.TryGetValue(id, out var scene)) return scene;

        throw new KeyNotFoundException($"Сцена с ID '{id}' не найдена.");
    }

    /// <summary>Проверяет, есть ли в сюжете сцена с таким идентификатором.</summary>
    /// <param name="id">Идентификатор сцены.</param>
    /// <exception cref="ArgumentException">Идентификатор пустой.</exception>
    public bool HasScene(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        return ScenesById.ContainsKey(id);
    }

    private Dictionary<string, Scene> BuildIndex()
    {
        var index = new Dictionary<string, Scene>();

        foreach (var scene in Scenes)
        {
            if (!index.TryAdd(scene.Id, scene))
                throw new InvalidOperationException($"Сцена с ID '{scene.Id}' встречается в сюжете дважды.");
        }

        return index;
    }
}