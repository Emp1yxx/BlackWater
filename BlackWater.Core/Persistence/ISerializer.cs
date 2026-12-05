using BlackWater.Core.Model;

namespace BlackWater.Core.Persistence;

/// <summary>
/// Записывает состояние игры в файл и читает его обратно.
/// </summary>
public interface ISerializer
{
    /// <summary>Сохраняет состояние игры в файл.</summary>
    /// <param name="state">Состояние игры.</param>
    /// <param name="path">Путь к файлу сохранения.</param>
    void Save(GameState state, string path);

    /// <summary>Читает состояние игры из файла.</summary>
    /// <param name="path">Путь к файлу сохранения.</param>
    /// <returns>Загруженное состояние игры.</returns>
    GameState Load(string path);
}