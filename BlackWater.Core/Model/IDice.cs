namespace BlackWater.Core.Model;

/// <summary>
/// Источник значений броска кубика.
/// </summary>
/// <remarks>
/// Абстракция позволяет отделить правила проверки от способа получения случайного
/// значения и подменять кубик детерминированной реализацией в тестах.
/// </remarks>
public interface IDice
{
    /// <summary>
    /// Выполняет один бросок в диапазоне, определённом <see cref="DiceRules"/>.
    /// </summary>
    int Roll();
}
