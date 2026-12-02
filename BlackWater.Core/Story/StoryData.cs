using System.Collections.Generic;

namespace BlackWater.Core.Story;

public class StoryData
{
    public string StartSceneId { get; set; }
    public List<Scene> Scenes { get; set; }
    private Dictionary<string, Scene> _scenesById { get; set; }

    public StoryData()
    {
        
    }

    public Scene GetScene(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);  

        if (_scenesById.TryGetValue(id, out var scene)) return scene;

        throw new KeyNotFoundException($"Сцена с ID '{id}' не найдена.");
    }

    public bool HasScene(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        return _scenesById.ContainsKey(id);
    }
}