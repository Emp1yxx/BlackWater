using System;
using System.Collections.Generic;
using System.Linq;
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

        if (strength + dexterity + will != TotalStatPoints) throw new ArgumentException($"Сумма характеристик должна быть равна {TotalStatPoints}");

        Stats[Stat.Strength] = strength;
        Stats[Stat.Dexterity] = dexterity;
        Stats[Stat.Will] = will;
    }

    public int GetStat(Stat stat) => Stats[stat];

    public bool HasItem(string id) => Inventory.Any(item => item.Id == id);
    public bool AddItem(Item item)
    {
        if (item == null || Inventory.Count >= MaxInventorySize) return false;
        else if (HasItem(item.Id)) return false;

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

    public void SetPenalty(int penalty) => Penalty = penalty;
    public void ResetPenalty() => Penalty = 0;
}