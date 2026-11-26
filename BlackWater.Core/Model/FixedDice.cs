namespace BlackWater.Core.Model;

public class FixedDice : IDice
{
    private readonly Queue<int> _rolls = new Queue<int>();

    public FixedDice(params int[] rolls)
    {
        foreach (int roll in rolls)
        {
            if (roll >= DiceRules.MinRoll && roll <= DiceRules.MaxRoll) _rolls.Enqueue(roll);
            else throw new ArgumentOutOfRangeException(nameof(rolls), $"Значение броска должно быть от {DiceRules.MinRoll} до {DiceRules.MaxRoll}.");
        }
    }

    public int Roll()
    {
        if (_rolls.Count == 0) throw new InvalidOperationException("В FixedDice закончились заданные значения.");
        return _rolls.Dequeue();
    }
}