namespace BlackWater.Core.Story;

public class StoryData
{
    public string StartSceneId { get; set; } = string.Empty;
    public List<Scene> Scenes { get; set; } = new List<Scene>();

    private Dictionary<string, Scene>? _scenesById;

    private Dictionary<string, Scene> Index => _scenesById ??= BuildIndex();

    public StoryData()
    {

    }

    public Scene GetScene(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        if (Index.TryGetValue(id, out var scene)) return scene;

        throw new KeyNotFoundException($"Сцена с ID '{id}' не найдена.");
    }

    public bool HasScene(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        return Index.ContainsKey(id);
    }

    private Dictionary<string, Scene> BuildIndex()
    {
        var index = new Dictionary<string, Scene>();

        foreach (var scene in Scenes)
        {
            if (!index.TryAdd(scene.Id, scene))
                throw new InvalidOperationException($"Сцена с ID '{scene.Id}' встречается в сюжете дважды.");
        }

        return index;
    }
}