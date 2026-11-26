using BlackWater.Core.Model;

namespace BlackWater.Core.Story;

public class CheckInfo
{
    public Stat Stat { get; set; }

    public int Threshold { get; set; }

    public string BonusItem { get; set; }
    
    public int Bonus { get; set; }

    public CheckInfo()
    {
        
    }
    public CheckInfo(Stat stat, int threshold, string bonusItem, int bonus)
    {
        Stat = stat; 
        Threshold = threshold;
        BonusItem = bonusItem;
        Bonus = bonus;
    }
}