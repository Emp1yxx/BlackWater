using System.Drawing;

namespace BlackWater.WinForms;

/// <summary>
/// Отдаёт иллюстрацию сцены по её идентификатору. Имя файла в папке равно SceneId.
/// Каждая картинка читается один раз и хранится в кэше до закрытия программы.
/// </summary>
public sealed class SceneImages : IDisposable
{
    private static readonly string[] Extensions = { ".jpeg", ".jpg", ".png" };

    private readonly string _folder;
    private readonly Dictionary<string, Image?> _cache = new();

    /// <summary>Создаёт хранилище картинок.</summary>
    /// <param name="folder">Папка с иллюстрациями.</param>
    public SceneImages(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        _folder = folder;
    }

    /// <summary>Возвращает картинку сцены или <see langword="null"/>, если файла нет или он повреждён.</summary>
    /// <remarks>Картинкой владеет это хранилище: вызывающий код её не освобождает.</remarks>
    public Image? Get(string sceneId)
    {
        if (string.IsNullOrWhiteSpace(sceneId)) return null;

        if (_cache.TryGetValue(sceneId, out var cached)) return cached;

        var image = Load(sceneId);
        _cache[sceneId] = image;
        return image;
    }

    private Image? Load(string sceneId)
    {
        foreach (string extension in Extensions)
        {
            string path = Path.Combine(_folder, sceneId + extension);
            if (!File.Exists(path)) continue;

            try
            {
                // Копия в Bitmap, чтобы файл не оставался заблокированным.
                using var stream = File.OpenRead(path);
                using var raw = Image.FromStream(stream);
                return new Bitmap(raw);
            }
            catch (Exception ex) when (ex is IOException or ArgumentException or OutOfMemoryException)
            {
                return null;
            }
        }

        return null;
    }

    /// <summary>Освобождает все загруженные картинки.</summary>
    public void Dispose()
    {
        foreach (var image in _cache.Values)
            image?.Dispose();

        _cache.Clear();
    }
}