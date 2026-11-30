namespace BlackWater.Core.Model;

/// <summary>
/// Кубик, возвращающий псевдослучайный результат броска.
/// </summary>
public class RandomDice : IDice
{
    private readonly Random _random;

    public RandomDice()
    {
        _random = new Random();
    }

    /// <inheritdoc />
    public int Roll()
    {
        return _random.Next(DiceRules.MinRoll, DiceRules.MaxRoll + 1);
    }
}
