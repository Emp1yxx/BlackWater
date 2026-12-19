using BlackWater.Core.Model;

namespace BlackWater.WinForms;

/// <summary>
/// Превращает данные игры в строки для экрана. Здесь нет ни одного элемента WinForms,
/// поэтому класс можно проверять обычными тестами.
/// </summary>
public static class TextFormatter
{
    private static readonly Dictionary<Stat, string> StatNames = new()
    {
        { Stat.Strength, "Сила" },
        { Stat.Dexterity, "Ловкость" },
        { Stat.Will, "Воля" }
    };

    /// <summary>Русское название характеристики.</summary>
    public static string StatName(Stat stat) => StatNames.GetValueOrDefault(stat, stat.ToString());

    /// <summary>Строка с разбором проверки: из каких чисел получился итог.</summary>
    public static string FormatCheck(CheckResult check)
    {
        ArgumentNullException.ThrowIfNull(check);

        string verdict = check.Success ? "успех" : "провал";
        return $"Проверка: бросок {check.Roll} + характеристика {check.StatValue} + бонус {check.Bonus} " +
               $"− помеха {check.Penalty} = {check.Total}, порог {check.Threshold}: {verdict}";
    }

    /// <summary>Строки вида «Сила: 2» для всех характеристик.</summary>
    public static IReadOnlyList<string> StatLines(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);

        return Enum.GetValues<Stat>()
            .Select(stat => $"{StatName(stat)}: {player.GetStat(stat)}")
            .ToList();
    }

    /// <summary>Список предметов по строкам или слово «пуст».</summary>
    public static string InventoryText(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);

        return player.Inventory.Count == 0
            ? "пуст"
            : string.Join(Environment.NewLine, player.Inventory.Select(item => "• " + item.Name));
    }

    /// <summary>Убирает из сообщения исключения хвост « (Parameter '...')», игроку он не нужен.</summary>
    public static string CleanMessage(string message)
    {
        ArgumentNullException.ThrowIfNull(message);

        int index = message.IndexOf(" (Parameter", StringComparison.Ordinal);
        return index >= 0 ? message[..index] : message;
    }
}