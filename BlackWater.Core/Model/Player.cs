using System.Text.Json.Serialization;

namespace BlackWater.Core.Model;

public class Player
{
    private const int MaxInventorySize = 3;

    private const int TotalStatPoints = 3;
    private const int MaxPointsPerStat = 2;
    private const int MinPointsPerStat = 0;

    [JsonInclude]
    public Dictionary<Stat, int> Stats { get; private set; }

    [JsonInclude]
    public List<Item> Inventory { get; private set; }

    [JsonInclude]
    public int Penalty { get; private set; }

    public Player()
    {
        Stats = new Dictionary<Stat, int>
        {
            { Stat.Strength, 0 },
            { Stat.Dexterity, 0 },
            { Stat.Will, 0 }
        };
        Inventory = new List<Item>();
    }

    public void DistributePoints(int strength, int dexterity, int will)
    {
        int[] stats = { strength, dexterity, will };

        foreach (int value in stats)
        {
            if (value < MinPointsPerStat || value > MaxPointsPerStat)
            {
                throw new ArgumentOutOfRangeException(
                nameof(stats),
                $"Каждая характеристика должна находиться между {MinPointsPerStat} и {MaxPointsPerStat}.");
            }
        }

        if (strength + dexterity + will != TotalStatPoints) throw new ArgumentException($"Сумма характеристик должна быть равна {TotalStatPoints}.");

        Stats[Stat.Strength] = strength;
        Stats[Stat.Dexterity] = dexterity;
        Stats[Stat.Will] = will;
    }

    public int GetStat(Stat stat) => Stats.TryGetValue(stat, out int value) ? value : 0;

    public bool HasItem(string id) => Inventory.Any(item => item.Id == id);
    public bool AddItem(Item item)
    {
        if (item == null || Inventory.Count >= MaxInventorySize) return false;
        if (HasItem(item.Id)) return false;

        Inventory.Add(item);
        return true;
    }

    public bool RemoveItem(string id)
    {
        if (!HasItem(id)) return false;

        var item = Inventory.First(i => i.Id == id);
        Inventory.Remove(item);
        return true;
    }

    public void SetPenalty(int penalty)
    {
        if (penalty < 0) throw new ArgumentOutOfRangeException(nameof(penalty), "Величина помехи не может быть отрицательной.");

        Penalty = penalty;
    }
    public void ResetPenalty() => Penalty = 0;

}