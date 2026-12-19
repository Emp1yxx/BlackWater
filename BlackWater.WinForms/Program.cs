using BlackWater.Core.Persistence;
using BlackWater.Core.Story;

namespace BlackWater.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        StoryData story;
        try
        {
            string storyPath = Path.Combine(AppContext.BaseDirectory, "Resources", "story.json");
            story = StoryLoader.LoadFromFile(storyPath);
        }
        catch (Exception ex) when (ex is StoryFormatException or IOException)
        {
            MessageBox.Show($"Не удалось загрузить сюжет:\n{ex.Message}", "Чёрная вода",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        string savePath = Path.Combine(AppContext.BaseDirectory, "saves", "save.json");
        var saves = new SaveManager(new JsonGameSerializer(), savePath);

        string imagesPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Images");
        using var images = new SceneImages(imagesPath);

        Application.Run(new MainMenuForm(story, saves, images));
    }
}

