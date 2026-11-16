namespace BlackWater.Core.Model;

/// <summary>
/// Represents a six-sided dice that generates random rolls.
/// </summary>
public class RandomDice : IDice
{
    private readonly Random _random;

    /// <summary>
    /// Initializes a new instance of the <see cref="RandomDice"/> class.
    /// </summary>
    public RandomDice()
    {
        _random = new Random();
    }

    /// <summary>
    /// Rolls the dice and returns a value between 1 and 6.
    /// </summary>
    /// <returns>A number from 1 to 6 inclusive</returns>
    public int Roll()
    {
        return _random.Next(1, 7); // Returns a number between 1 and 6 inclusive
    }
}