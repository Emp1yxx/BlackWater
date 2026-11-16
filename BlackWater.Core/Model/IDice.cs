namespace BlackWater.Core.Model;

/// <summary>
/// Represents a six-sided dice
/// </summary>
public interface IDice
{
    /// <summary>
    /// Rolls the dice and returns a value between 1 and 6.
    /// </summary>
    /// <returns></returns>
    int Roll();
}