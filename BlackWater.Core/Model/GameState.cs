using System.Text.Json.Serialization;

namespace BlackWater.Core.Model;

/// <summary>
/// Сериализуемое состояние игрового прохождения.
/// </summary>
public class GameState
{
    /// <summary>Текущее состояние персонажа.</summary>
    [JsonInclude]
    public Player Player { get; private set; } = new Player();

    /// <summary>Идентификатор активной сцены.</summary>
    [JsonInclude]
    public string SceneId { get; private set; } = string.Empty;

    /// <summary>Флаги сюжетных событий, уже произошедших в прохождении.</summary>
    [JsonInclude]
    public HashSet<string> Flags { get; private set; } = new HashSet<string>();

    /// <summary>Создаёт пустое состояние для десериализации.</summary>
    public GameState()
    {

    }

    /// <summary>Создаёт состояние для указанного персонажа и начальной сцены.</summary>
    public GameState(Player player, string sceneId)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentException.ThrowIfNullOrWhiteSpace(sceneId);
        Player  = player;
        SceneId = sceneId;
    }

    /// <summary>Проверяет, был ли установлен сюжетный флаг.</summary>
    public bool HasFlag(string flag)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(flag);
        return Flags.Contains(flag);
    } 
    /// <summary>Устанавливает сюжетный флаг.</summary>
    /// <remarks>Повторная установка того же флага не меняет состояние.</remarks>
    public void SetFlag(string flag)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(flag);
        Flags.Add(flag);
    }
    /// <summary>Снимает сюжетный флаг, если он был установлен.</summary>
    public void RemoveFlag(string flag) => Flags.Remove(flag);

    /// <summary>Перемещает прохождение в сцену с указанным идентификатором.</summary>
    public void MoveToScene(string scene)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scene);
        SceneId = scene;
    }
}
