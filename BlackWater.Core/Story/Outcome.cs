namespace BlackWater.Core.Story;

public class Outcome
{
    public string Text { get; set; } 

    public List<Effect> Effects { get; set; }

    public string NextScene { get; set; }
    public bool StayInScene {get; set; }

    public Outcome()
    {
        
    }

    public Outcome(string text, string nextScene, bool stayInScene)
    {
        Text = text;
        Effects = new List<Effect>();
        NextScene = nextScene;
        StayInScene = stayInScene;
    }
}

