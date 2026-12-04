using BlackWater.Core.Model;

namespace BlackWater.Core.Story;

/// <summary> Описание проверки характеристики, которой сопровождается пункт выбора. </summary>
public class CheckInfo
{
    /// <summary> Проверяемая характеристика.</summary>
    public Stat Stat { get; set; }

    /// <summary> Порог успеха: 6 для простой проверки, 8 для опасной.</summary>
    public int Threshold { get; set; }

    /// <summary> Идентификатор предмета, дающего бонус. Пустая строка означает, что бонуса нет. </summary>
    public string BonusItem { get; set; } = string.Empty;

    /// <summary> Размер бонуса, если нужный предмет есть у игрока.</summary>
    public int Bonus { get; set; }

    /// <summary> Создаёт пустое описание проверки для десериализации.</summary>
    public CheckInfo()
    {
    }

    /// <summary>Создаёт описание проверки.</summary>
    /// <param name="stat">Проверяемая характеристика.</param>
    /// <param name="threshold">Порог успеха.</param>
    /// <param name="bonusItem">Предмет-бонус или пустая строка.</param>
    /// <param name="bonus">Размер бонуса.</param>
    public CheckInfo(Stat stat, int threshold, string bonusItem = "", int bonus = 0)
    {
        Stat = stat;
        Threshold = threshold;
        BonusItem = bonusItem;
        Bonus = bonus;
    }
}