namespace BlackWater.Core.Model;

/// <summary>
/// Неизменяемый результат проверки характеристики со всеми составляющими итогового значения.
/// </summary>
public class CheckResult
{
    /// <summary>Признак успешного прохождения порога.</summary>
    public bool Success { get; }

    /// <summary>Результат броска кубика.</summary>
    public int Roll { get; }

    /// <summary>Значение характеристики, использованное в проверке.</summary>
    public int StatValue { get; }

    /// <summary>Положительный модификатор проверки.</summary>
    public int Bonus { get; }

    /// <summary>Величина помехи, вычтенная из результата.</summary>
    public int Penalty { get; }

    /// <summary>Итоговое значение: характеристика + бросок + бонус − помеха.</summary>
    public int Total { get; }

    /// <summary>Минимальное итоговое значение для успешной проверки.</summary>
    public int Threshold { get; }

    /// <summary>Формирует результат проверки из её исходных значений.</summary>
    public CheckResult(int roll, int statValue, int bonus, int penalty, int threshold)
    {
        Roll      = roll;
        StatValue = statValue;
        Bonus     = bonus;
        Penalty   = penalty;
        Threshold = threshold;
        Total     = statValue + roll + bonus - penalty;
        Success   = Total >= Threshold;
    }
}
