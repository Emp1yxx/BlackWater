namespace BlackWater.Core.Model;

public class CheckService
{
    private readonly IDice _dice;

    public CheckService(IDice dice)
    {
        ArgumentNullException.ThrowIfNull(dice);
        _dice = dice;
    }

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