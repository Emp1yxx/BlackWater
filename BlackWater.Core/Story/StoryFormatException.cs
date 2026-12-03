namespace BlackWater.Core.Story;

/// <summary>
/// Исключение, указывающее на некорректную структуру или недопустимое содержимое сюжетного файла.
/// </summary>
public sealed class StoryFormatException : Exception
{
    /// <summary>Создаёт исключение с описанием нарушения формата.</summary>
    public StoryFormatException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Создаёт исключение с описанием нарушения формата и исходной причиной ошибки.
    /// </summary>
    public StoryFormatException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
