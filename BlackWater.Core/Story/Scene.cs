namespace BlackWater.Core.Story;

/// <summary> Сцена сюжета: текст, варианты выбора и признак концовки. </summary>
public class Scene
{
    /// <summary> Уникальный идентификатор сцены. По нему идут переходы и хранится позиция в сохранении.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary> Текст, который видит игрок при входе в сцену.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary> Равно <see langword="true"/>, если сцена является концовкой: после неё игра заканчивается.</summary>
    public bool IsEnding { get; set; }

    /// <summary> Пункты выбора. У концовки список пустой.</summary>
    public List<Choice> Choices { get; set; } = new List<Choice>();

    /// <summary> Создаёт пустую сцену для десериализации.</summary>
    public Scene()
    {
    }

    /// <summary> Создаёт сцену.</summary>
    /// <param name="id">Уникальный идентификатор сцены.</param>
    /// <param name="text">Текст сцены.</param>
    /// <param name="isEnding">Признак концовки.</param>
    /// <param name="choices">Пункты выбора или <see langword="null"/>, если их нет.</param>
    /// <exception cref="ArgumentException"><paramref name="id"/> пустой.</exception>
    public Scene(string id, string text, bool isEnding = false, List<Choice>? choices = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        Id = id;
        Text = text;
        IsEnding = isEnding;
        Choices = choices ?? new List<Choice>();
    }
}