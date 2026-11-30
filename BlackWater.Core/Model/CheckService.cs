namespace BlackWater.Core.Model;

/// <summary>
/// Выполняет игровые проверки характеристик с учётом броска, бонуса и временной помехи персонажа.
/// </summary>
public class CheckService
{
    private readonly IDice _dice;

    /// <summary>Создаёт сервис проверок с указанным источником бросков.</summary>
    public CheckService(IDice dice)
    {
        ArgumentNullException.ThrowIfNull(dice);
        _dice = dice;
    }

    /// <summary>
    /// Выполняет проверку характеристики и возвращает детализированный результат расчёта.
    /// </summary>
    /// <remarks>
    /// Помеха персонажа применяется к этой проверке независимо от её исхода и сразу после этого сбрасывается.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Выбрасывается, если порог не положительный или бонус отрицательный.
    /// </exception>
    public CheckResult Perform(Player player, Stat stat, int threshold, int bonus)
    {
        ArgumentNullException.ThrowIfNull(player);
        if (threshold <= 0) throw new ArgumentOutOfRangeException(nameof(threshold),"Порог проверки должен быть больше нуля.");
        if (bonus < 0) throw new ArgumentOutOfRangeException(nameof(bonus),"Бонус не может быть отрицательным.");

        int statValue = player.GetStat(stat);
        int roll = _dice.Roll();
        int penalty = player.Penalty;

        var checkResult = new CheckResult(roll, statValue, bonus, penalty, threshold);

        player.ResetPenalty();
        return checkResult;
    }
}
