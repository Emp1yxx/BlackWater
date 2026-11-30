using System.Text.Json.Serialization;

namespace BlackWater.Core.Model;

/// <summary>
/// Состояние персонажа: характеристики, инвентарь и временная помеха для следующей проверки.
/// </summary>
public class Player
{
    private const int MaxInventorySize = 3;

    private const int TotalStatPoints = 3;
    private const int MaxPointsPerStat = 2;
    private const int MinPointsPerStat = 0;

    /// <summary>Значения характеристик персонажа.</summary>
    [JsonInclude]
    public Dictionary<Stat, int> Stats { get; private set; }

    /// <summary>Предметы, которыми владеет персонаж.</summary>
    [JsonInclude]
    public List<Item> Inventory { get; private set; }

    /// <summary>
    /// Помеха, которая вычитается из результата ближайшей проверки и затем сбрасывается.
    /// </summary>
    [JsonInclude]
    public int Penalty { get; private set; }

    /// <summary>Создаёт персонажа с нулевыми характеристиками и пустым инвентарём.</summary>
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

    /// <summary>
    /// Распределяет стартовые очки между всеми характеристиками.
    /// </summary>
    /// <remarks>
    /// Распределение применяется целиком: изменить одну характеристику, не задав остальные, нельзя.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Выбрасывается, если значение отдельной характеристики выходит за допустимые границы.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// Выбрасывается, если сумма значений не равна доступному числу очков.
    /// </exception>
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

    /// <summary>Возвращает значение характеристики или <c>0</c>, если она отсутствует в наборе.</summary>
    public int GetStat(Stat stat) => Stats.TryGetValue(stat, out int value) ? value : 0;

    /// <summary>Проверяет наличие предмета по его идентификатору.</summary>
    public bool HasItem(string id) => Inventory.Any(item => item.Id == id);

    /// <summary>
    /// Добавляет предмет в инвентарь, если в нём есть свободное место и предмет с тем же идентификатором отсутствует.
    /// </summary>
    /// <returns><see langword="true"/>, если предмет был добавлен; иначе <see langword="false"/>.</returns>
    public bool AddItem(Item item)
    {
        if (item == null || Inventory.Count >= MaxInventorySize) return false;
        if (HasItem(item.Id)) return false;

        Inventory.Add(item);
        return true;
    }

    /// <summary>Удаляет предмет с указанным идентификатором из инвентаря.</summary>
    /// <returns><see langword="true"/>, если предмет был найден и удалён; иначе <see langword="false"/>.</returns>
    public bool RemoveItem(string id)
    {
        if (!HasItem(id)) return false;

        var item = Inventory.First(i => i.Id == id);
        Inventory.Remove(item);
        return true;
    }

    /// <summary>Устанавливает величину временной помехи для следующей проверки.</summary>
    /// <exception cref="ArgumentOutOfRangeException">Выбрасывается для отрицательной помехи.</exception>
    public void SetPenalty(int penalty)
    {
        if (penalty < 0) throw new ArgumentOutOfRangeException(nameof(penalty), "Величина помехи не может быть отрицательной.");

        Penalty = penalty;
    }
    /// <summary>Сбрасывает временную помеху после её применения.</summary>
    public void ResetPenalty() => Penalty = 0;

}
