namespace BlackWater.Core.Model;

/// <summary>
/// Item in the inventory of a character.
/// </summary>
public class Item
{
    /// <summary>
    /// Gets or sets the ID of the item.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the name of the item.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Initializes a new instance of the <see cref="Item"/> class.
    /// Required for JSON deserialization.
    /// </summary>
    public Item()
    {
        
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Item"/> class.
    /// </summary>
    /// <param name="id">The ID of the item.</param>
    /// <param name="name">The name of the item.</param>
    public Item(string id, string name)
    {
        Id = id;
        Name = name;
    }


}