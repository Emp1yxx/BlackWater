namespace BlackWater.Core.Story;

/// <summary> Вид эффекта, который применяется к состоянию игры после выбора пункта. </summary>
public enum EffectType
{
    /// <summary> Выдать игроку предмет. Значение эффекта: идентификатор предмета.</summary>
    GiveItem,

    /// <summary> Забрать у игрока предмет. Значение эффекта: идентификатор предмета.</summary>
    RemoveItem,

    /// <summary> Поставить флаг сюжета. Значение эффекта: имя флага.</summary>
    SetFlag,

    /// <summary> Наложить помеху на следующую проверку. Значение эффекта: величина помехи числом.</summary>
    SetPenalty
}