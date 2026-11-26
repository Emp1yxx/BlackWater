using System.Text.Json.Serialization;

namespace BlackWater.Core.Model;

public class GameState
{
    [JsonInclude]
    public Player Player { get; private set; } = new Player();

    [JsonInclude]
    public string SceneId { get; private set; } = string.Empty;

    [JsonInclude]
    public HashSet<string> Flags { get; private set; } = new HashSet<string>();

    public GameState()
    {

    }

    public GameState(Player player, string sceneId)
    {
        ArgumentNullException.ThrowIfNull(player);
        ArgumentException.ThrowIfNullOrWhiteSpace(sceneId);
        Player  = player;
        SceneId = sceneId;
    }

    public bool HasFlag(string flag)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(flag);
        return Flags.Contains(flag);
    } 
    public void SetFlag(string flag)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(flag);
        Flags.Add(flag);
    }
    public void RemoveFlag(string flag) => Flags.Remove(flag);
    public void MoveToScene(string scene)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scene);
        SceneId = scene;
    }
}