namespace BlackWater.Core.Story;

/// <summary> Эффект, который применяется к состоянию игры после выбора пункта.</summary>
public class Effect
{
    /// <summary>Вид эффекта.</summary>
    public EffectType Type { get; set; }

    /// <summary>
    /// Параметр эффекта: идентификатор предмета (<see cref="EffectType.GiveItem"/>, <see cref="EffectType.RemoveItem"/>),
    /// имя флага (<see cref="EffectType.SetFlag"/>) или величина помехи числом (<see cref="EffectType.SetPenalty"/>).
    /// </summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>Создаёт пустой эффект для десериализации.</summary>
    public Effect()
    {
    }

    /// <summary>Создаёт эффект.</summary>
    /// <param name="type">Вид эффекта.</param>
    /// <param name="value">Параметр эффекта.</param>
    /// <exception cref="ArgumentException"><paramref name="value"/> пустой.</exception>
    public Effect(EffectType type, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);

        Type = type;
        Value = value;
    }
}