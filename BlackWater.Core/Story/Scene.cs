namespace BlackWater.Core.Story;

public class Scene
{
    public string Id { get; set; } = "";
    public string Text { get; set; } = "";
    public bool IsEnding { get; set; } = false;
    public List<Choice> Choices {  get; set; } = new List<Choice>();

    public Scene()
    {
        
    }
    public Scene(string id, string text)
    {
        Id = id;
        Text = text;
    }
}