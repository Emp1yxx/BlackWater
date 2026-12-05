using System.Text.Encodings.Web;
using System.Text.Json;
using BlackWater.Core.Model;

namespace BlackWater.Core.Persistence;

/// <summary>
/// Сохраняет <see cref="GameState"/> в JSON-файл с помощью System.Text.Json.
/// </summary>
public class JsonGameSerializer : ISerializer
{
    private static readonly JsonSerializerOptions _options = new JsonSerializerOptions
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>Записывает состояние во временный файл, затем подменяет им основной.</summary>
    /// <param name="state">Состояние игры.</param>
    /// <param name="path">Путь к файлу сохранения.</param>
    /// <exception cref="ArgumentNullException"><paramref name="state"/> равен <see langword="null"/>.</exception>
    /// <exception cref="ArgumentException">Путь пустой.</exception>
    /// <exception cref="IOException">Не удалось записать файл.</exception>
    /// <remarks>
    /// Запись через временный файл не оставит повреждённое сохранение, если программу закроют посреди записи.
    /// </remarks>
    public void Save(GameState state, string path)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        string? directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);

        string tempPath = path + ".tmp";
        File.WriteAllText(tempPath, JsonSerializer.Serialize(state, _options));
        File.Move(tempPath, path, overwrite: true);
    }

    /// <summary>Читает состояние игры из JSON-файла.</summary>
    /// <param name="path">Путь к файлу сохранения.</param>
    /// <exception cref="ArgumentException">Путь пустой.</exception>
    /// <exception cref="IOException">Не удалось прочитать файл.</exception>
    /// <exception cref="JsonException">Файл содержит некорректный JSON.</exception>
    /// <exception cref="InvalidDataException">Файл пуст.</exception>
    public GameState Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<GameState>(json, _options)
            ?? throw new InvalidDataException("Файл сохранения пуст.");
    }
}