using System.Text.Json;
using BlackWater.Core.Model;

namespace BlackWater.Core.Persistence;

/// <summary>
/// Управляет единственным файлом сохранения: записывает, безопасно читает и удаляет его.
/// </summary>
public class SaveManager
{
    private readonly ISerializer _serializer;

    /// <summary>Путь к файлу сохранения.</summary>
    public string SavePath { get; }

    /// <summary>Создаёт менеджер сохранений.</summary>
    /// <param name="serializer">Сериализатор состояния.</param>
    /// <param name="savePath">Путь к файлу сохранения.</param>
    /// <exception cref="ArgumentNullException"><paramref name="serializer"/> равен <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Путь пустой.</exception>
    public SaveManager(ISerializer serializer, string savePath)
    {
        ArgumentNullException.ThrowIfNull(serializer);
        ArgumentException.ThrowIfNullOrWhiteSpace(savePath);

        _serializer = serializer;
        SavePath = savePath;
    }

    /// <summary>Равно <see langword="true"/>, если файл сохранения существует.</summary>
    public bool HasSave => File.Exists(SavePath);

    private static bool HasValidStats(Player player)
    {
        if (player.Stats is null) return false;
        var values = Enum.GetValues<Stat>().Select(player.GetStat).ToList();

        return values.All(v => v >= 0 && v <= 2) && values.Sum() == 3;
    }

    /// <summary>Сохраняет состояние игры.</summary>
    /// <param name="state">Состояние игры.</param>
    /// <exception cref="IOException">Не удалось записать файл.</exception>
    public void Save(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        _serializer.Save(state, SavePath);
    }

    /// <summary>Пытается загрузить сохранение, не бросая исключений при проблемах с файлом.</summary>
    /// <param name="error">Описание проблемы или <see langword="null"/>, если загрузка удалась.</param>
    /// <returns>Состояние игры или <see langword="null"/>, если сохранение отсутствует или повреждено.</returns>
    public GameState? TryLoad(out string? error)
    {
        error = null;

        if (!HasSave)
        {
            error = "Сохранение не найдено.";
            return null;
        }

        try
        {
            var state = _serializer.Load(SavePath);

            if (state.Player is null || state.Flags is null || string.IsNullOrWhiteSpace(state.SceneId))
            {
                error = "Сохранение повреждено: в нём нет игрока, флагов или текущей сцены.";
                return null;
            }

        if (state.Player.Penalty < 0 || state.Player.Penalty > 1)
            {
                error = "Сохранения повреждено: неверная помеха";
                return null;
            }

        if (state.Player.Inventory is null || state.Player.Inventory.Count > 3)
            {
                error = "Сохранение повреждено: неверный инвентарь";
                return null;
            }
        
        if (!HasValidStats(state.Player))
            {
                error = "Сохранение повреждено: неверные характеристики";
                return null;
            }

            return state;
        }
        catch (Exception ex) when (ex is JsonException or IOException or InvalidDataException or UnauthorizedAccessException)
        {
            error = $"Не удалось прочитать сохранение: {ex.Message}";
            return null;
        }
    }

    /// <summary>Удаляет файл сохранения, если он есть.</summary>
    /// <exception cref="IOException">Не удалось удалить файл.</exception>
    public void Delete()
    {
        if (File.Exists(SavePath)) File.Delete(SavePath);
    }
}