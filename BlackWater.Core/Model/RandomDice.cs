namespace BlackWater.Core.Model;

public class RandomDice : IDice
{
    private readonly Random _random;

    public RandomDice()
    {
        _random = new Random();
    }

    public int Roll()
    {
        return _random.Next(DiceRules.MinRoll, DiceRules.MaxRoll + 1);
    }
}