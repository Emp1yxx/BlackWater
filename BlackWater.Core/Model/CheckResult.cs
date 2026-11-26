namespace BlackWater.Core.Model;

public class CheckResult
{
    public bool Success { get; }
    public int Roll { get; }
    public int StatValue { get; }
    public int Bonus { get; }
    public int Penalty { get; }
    public int Total { get; }
    public int Threshold { get; }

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