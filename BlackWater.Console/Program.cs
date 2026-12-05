using BlackWater.Core.Persistence;
using BlackWater.Core.Story;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

try
{
    string storyPath = Path.Combine(AppContext.BaseDirectory, "Resources", "story.json");
    var story = StoryLoader.LoadFromFile(storyPath);

    string savePath = Path.Combine(AppContext.BaseDirectory, "saves", "save.json");
    var saves = new SaveManager(new JsonGameSerializer(), savePath);

    new ConsoleUI(story, saves).Run();
}
catch (StoryFormatException ex)
{
    Console.WriteLine($"Ошибка в файле сюжета: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"Не удалось прочитать файл сюжета: {ex.Message}");
}