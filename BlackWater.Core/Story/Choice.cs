namespace BlackWater.Core.Story;

/// <summary> Пункт выбора в сцене: текст, условия показа, необязательная проверка и исходы.</summary>
public class Choice
{
    /// <summary> Текст пункта в меню.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary> Идентификатор предмета: пункт виден, только если он есть у игрока. Пусто — условия нет.</summary>
    public string RequiresItem { get; set; } = string.Empty;

    /// <summary> Имя флага: пункт виден, только если флаг поставлен. Пусто — условия нет.</summary>
    public string RequiresFlag { get; set; } = string.Empty;

    /// <summary> Имя флага: пункт скрывается, если флаг поставлен. Пусто — условия нет.</summary>
    public string HiddenIfFlag { get; set; } = string.Empty;

    /// <summary> Проверка характеристики или <see langword="null"/>, если проверки нет.</summary>
    public CheckInfo? Check { get; set; }

    /// <summary> Исход успеха или единственный исход, если проверки нет. Обязателен.</summary>
    public Outcome? OnSuccess { get; set; }

    /// <summary> Исход провала. Обязателен, только если задана проверка.</summary>
    public Outcome? OnFail { get; set; }

    /// <summary> Создаёт пустой пункт для десериализации.</summary>
    public Choice()
    {
    }

    /// <summary>Создаёт пункт выбора.</summary>
    /// <param name="text">Текст пункта.</param>
    /// <param name="onSuccess">Исход успеха.</param>
    /// <param name="check">Проверка или <see langword="null"/>.</param>
    /// <param name="onFail">Исход провала (нужен вместе с проверкой).</param>
    /// <param name="requiresItem">Нужный предмет или пустая строка.</param>
    /// <param name="requiresFlag">Нужный флаг или пустая строка.</param>
    /// <param name="hiddenIfFlag">Флаг, скрывающий пункт, или пустая строка.</param>
    public Choice(string text, Outcome onSuccess, CheckInfo? check = null, Outcome? onFail = null,
                  string requiresItem = "", string requiresFlag = "", string hiddenIfFlag = "")
    {
        ArgumentNullException.ThrowIfNull(onSuccess);

        Text = text;
        OnSuccess = onSuccess;
        Check = check;
        OnFail = onFail;
        RequiresItem = requiresItem;
        RequiresFlag = requiresFlag;
        HiddenIfFlag = hiddenIfFlag;
    }
}