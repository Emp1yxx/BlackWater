namespace BlackWater.Core.Model;

public class Item
{
    public string Id { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;

    public Item()
    {
        
    }

    public Item(string id, string name)
    {
        Id   = id;
        Name = name;
    }
}