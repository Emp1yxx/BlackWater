using BlackWater.Core.Model;

namespace BlackWater.Core.Engine;

/// <summary>
/// Неизменяемый итог одного хода игрока: что произошло и что нужно показать на экране.
/// </summary>
/// <remarks>
/// Текст новой сцены сюда не входит: после хода интерфейс получает его
/// из свойства <c>Game.CurrentText</c>.
/// </remarks>
public class TurnResult
{
    /// <summary>Текст исхода выбранного пункта.</summary>
    public string Text { get; }

    /// <summary>Подробности проверки характеристики или <see langword="null"/>, если проверки не было.</summary>
    public CheckResult? Check { get; }

    /// <summary>
    /// Служебные сообщения о последствиях хода, например «Получен предмет: Ржавый нож»
    /// или «Инвентарь полон». Список может быть пустым, но не <see langword="null"/>.
    /// </summary>
    public IReadOnlyList<string> Messages { get; }

    /// <summary>Признак того, что после хода игра оказалась в сцене-концовке.</summary>
    public bool IsFinished { get; }

    /// <summary>Создаёт результат хода со служебными сообщениями.</summary>
    /// <param name="text">Текст исхода.</param>
    /// <param name="check">Результат проверки или <see langword="null"/>, если проверки не было.</param>
    /// <param name="messages">Служебные сообщения о последствиях хода.</param>
    /// <param name="isFinished">Признак окончания игры.</param>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="text"/> или <paramref name="messages"/> равен <see langword="null"/>.
    /// </exception>
    public TurnResult(string text, CheckResult? check, IReadOnlyList<string> messages, bool isFinished)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(messages);

        Text = text;
        Check = check;
        Messages = messages;
        IsFinished = isFinished;
    }

    /// <summary>Создаёт результат хода без служебных сообщений.</summary>
    /// <param name="text">Текст исхода.</param>
    /// <param name="check">Результат проверки или <see langword="null"/>, если проверки не было.</param>
    /// <param name="isFinished">Признак окончания игры.</param>
    /// <exception cref="ArgumentNullException"><paramref name="text"/> равен <see langword="null"/>.</exception>
    public TurnResult(string text, CheckResult? check, bool isFinished)
        : this(text, check, Array.Empty<string>(), isFinished)
    {
        
    }
}