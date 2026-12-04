namespace BlackWater.Core.Story;

/// <summary> Исход выбора: текст результата, эффекты и переход в следующую сцену. </summary>
public class Outcome
{
    /// <summary>Текст результата, который видит игрок.</summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>Эффекты, применяемые к состоянию игры. Может быть пустым.</summary>
    public List<Effect> Effects { get; set; } = new List<Effect>();

    /// <summary>Идентификатор следующей сцены. Пусто, если игрок остаётся в текущей сцене.</summary>
    public string NextScene { get; set; } = string.Empty;

    /// <summary>
    /// Явный признак того, что игрок остаётся в текущей сцене.
    /// Несовместим с заданным <see cref="NextScene"/>.
    /// </summary>
    public bool StayInScene { get; set; }

    /// <summary> Создаёт пустой исход для десериализации. </summary>
    public Outcome()
    {
    }

    /// <summary>Создаёт исход.</summary>
    /// <param name="text">Текст результата.</param>
    /// <param name="nextScene">Следующая сцена или пустая строка, если игрок остаётся.</param>
    /// <param name="stayInScene">Остаться в текущей сцене.</param>
    /// <param name="effects">Эффекты или <see langword="null"/>, если их нет.</param>
    public Outcome(string text, string nextScene = "", bool stayInScene = false, List<Effect>? effects = null)
    {
        Text = text;
        NextScene = nextScene;
        StayInScene = stayInScene;
        Effects = effects ?? new List<Effect>();
    }
}