namespace BlackWater.Core.Model;

/// <summary>
/// Кубик с заранее заданной последовательностью результатов.
/// </summary>
/// <remarks>
/// Предназначен прежде всего для воспроизводимых сценариев и автоматических тестов.
/// Каждый вызов <see cref="Roll"/> извлекает следующее значение из очереди.
/// </remarks>
public class FixedDice : IDice
{
    private readonly Queue<int> _rolls = new Queue<int>();

    /// <summary>
    /// Создаёт кубик с последовательностью допустимых результатов бросков.
    /// </summary>
    /// <param name="rolls">Значения, возвращаемые в порядке вызовов <see cref="Roll"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Выбрасывается, если хотя бы одно значение находится вне диапазона <see cref="DiceRules"/>.
    /// </exception>
    public FixedDice(params int[] rolls)
    {
        foreach (int roll in rolls)
        {
            if (roll >= DiceRules.MinRoll && roll <= DiceRules.MaxRoll) _rolls.Enqueue(roll);
            else throw new ArgumentOutOfRangeException(nameof(rolls), $"Значение броска должно быть от {DiceRules.MinRoll} до {DiceRules.MaxRoll}.");
        }
    }

    /// <inheritdoc />
    /// <exception cref="InvalidOperationException">
    /// Выбрасывается, когда заданная последовательность результатов исчерпана.
    /// </exception>
    public int Roll()
    {
        if (_rolls.Count == 0) throw new InvalidOperationException("В FixedDice закончились заданные значения.");
        return _rolls.Dequeue();
    }
}
