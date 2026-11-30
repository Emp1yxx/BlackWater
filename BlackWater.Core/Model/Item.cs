using System.Text.Json.Serialization;

namespace BlackWater.Core.Model;

/// <summary>
/// Предмет, который может находиться в инвентаре персонажа.
/// </summary>
public class Item
{
    /// <summary>
    /// Стабильный идентификатор предмета. По нему определяется уникальность предмета в инвентаре.
    /// </summary>
    [JsonInclude]
    public string Id { get; private set; } = string.Empty;

    /// <summary>Отображаемое название предмета.</summary>
    [JsonInclude]
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// Создаёт пустой предмет для десериализации.
    /// </summary>
    public Item()
    {
        
    }

    /// <summary>Создаёт предмет с указанными идентификатором и названием.</summary>
    /// <param name="id">Стабильный идентификатор предмета.</param>
    /// <param name="name">Отображаемое название.</param>
    public Item(string id, string name)
    {
        Id   = id;
        Name = name;
    }
}
