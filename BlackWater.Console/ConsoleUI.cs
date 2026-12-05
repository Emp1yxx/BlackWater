using BlackWater.Core.Engine;
using BlackWater.Core.Model;
using BlackWater.Core.Persistence;
using BlackWater.Core.Story;

/// <summary>
/// Консольный интерфейс: меню, создание персонажа и игровой цикл. Правил игры здесь нет,
/// всё решает <see cref="Game"/>.
/// </summary>
public class ConsoleUI
{
    private static readonly Dictionary<Stat, string> StatNames = new()
    {
        { Stat.Strength, "Сила" },
        { Stat.Dexterity, "Ловкость" },
        { Stat.Will, "Воля" }
    };

    private readonly StoryData _story;
    private readonly SaveManager _saves;

    /// <summary>Создаёт интерфейс.</summary>
    /// <param name="story">Загруженный сюжет.</param>
    /// <param name="saves">Менеджер сохранений.</param>
    public ConsoleUI(StoryData story, SaveManager saves)
    {
        ArgumentNullException.ThrowIfNull(story);
        ArgumentNullException.ThrowIfNull(saves);

        _story = story;
        _saves = saves;
    }

    /// <summary>Запускает главное меню.</summary>
    public void Run()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== ЧЁРНАЯ ВОДА ===");
            Console.WriteLine("1. Новая игра");
            if (_saves.HasSave) Console.WriteLine("2. Продолжить");
            Console.WriteLine("0. Выход");
            Console.Write("> ");

            string? input = Console.ReadLine()?.Trim();

            if (input is null || input == "0") return;
            if (input == "1") NewGame();
            else if (input == "2" && _saves.HasSave) ContinueGame();
            else Console.WriteLine("Введите номер из меню.");
        }
    }

    private void NewGame()
    {
        var player = CreateCharacter();
        var state = new GameState(player, _story.StartSceneId);
        Play(CreateGame(state));
    }

    private void ContinueGame()
    {
        var state = _saves.TryLoad(out string? error);
        if (state is null)
        {
            Console.WriteLine(error);
            return;
        }

        Game game;
        try
        {
            game = CreateGame(state);
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Сохранение не подходит к сюжету: {ex.Message}");
            return;
        }

        Play(game);
    }

    private Game CreateGame(GameState state) =>
        new Game(_story, new CheckService(new RandomDice()), state);

    private Player CreateCharacter()
    {
        Console.WriteLine();
        Console.WriteLine("Создание наёмника. Распредели 3 очка между характеристиками, не больше 2 в одну.");

        var player = new Player();
        while (true)
        {
            int strength = ReadInt("Сила (0-2): ", 0, 2);
            int dexterity = ReadInt("Ловкость (0-2): ", 0, 2);
            int will = ReadInt("Воля (0-2): ", 0, 2);

            try
            {
                player.DistributePoints(strength, dexterity, will);
                return player;
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(CleanMessage(ex.Message));
            }
        }
    }

    private void Play(Game game)
    {
        Console.WriteLine();
        Console.WriteLine("Команды: номер пункта, «и» — инвентарь, 0 — выйти с сохранением.");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine(game.CurrentText);

            if (game.IsFinished)
            {
                _saves.Delete();
                Console.WriteLine();
                Console.WriteLine("Нажмите Enter, чтобы вернуться в меню.");
                Console.ReadLine();
                return;
            }

            var choices = game.GetAvailableChoices();
            Console.WriteLine();
            for (int i = 0; i < choices.Count; i++)
                Console.WriteLine($"{i + 1}. {choices[i]}");

            int number = ReadChoice(game, choices.Count);
            if (number == 0)
            {
                SafeSave(game.State);
                Console.WriteLine("Игра сохранена.");
                return;
            }

            var result = game.Choose(number - 1);

            Console.WriteLine();
            if (result.Check is { } check)
            {
                string verdict = check.Success ? "успех" : "провал";
                Console.WriteLine(
                    $"[Проверка: бросок {check.Roll} + характеристика {check.StatValue} + бонус {check.Bonus} " +
                    $"− помеха {check.Penalty} = {check.Total}, порог {check.Threshold}: {verdict}]");
            }

            Console.WriteLine(result.Text);
            foreach (var message in result.Messages)
                Console.WriteLine($"[{message}]");

            SafeSave(game.State);
        }
    }

    private int ReadChoice(Game game, int count)
    {
        while (true)
        {
            Console.Write("> ");
            string? line = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (line is null || line == "0") return 0;
            if (line is "и" or "i")
            {
                ShowStatus(game);
                continue;
            }

            if (int.TryParse(line, out int number) && number >= 1 && number <= count) return number;

            Console.WriteLine($"Введите номер от 1 до {count}, «и» для инвентаря или 0 для выхода.");
        }
    }

    private static void ShowStatus(Game game)
    {
        var player = game.State.Player;

        string stats = string.Join(", ",
            player.Stats.Select(s => $"{StatNames.GetValueOrDefault(s.Key, s.Key.ToString())} {s.Value}"));
        string items = player.Inventory.Count == 0
            ? "пуст"
            : string.Join(", ", player.Inventory.Select(i => i.Name));

        Console.WriteLine($"Характеристики: {stats}");
        Console.WriteLine($"Инвентарь: {items}");
        if (player.Penalty > 0)
            Console.WriteLine($"Помеха: −{player.Penalty} к следующей проверке");
    }

    private void SafeSave(GameState state)
    {
        try
        {
            _saves.Save(state);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine($"[Не удалось сохранить игру: {ex.Message}]");
        }
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? line = Console.ReadLine();
            if (line is null) Environment.Exit(0);

            if (int.TryParse(line.Trim(), out int value) && value >= min && value <= max) return value;

            Console.WriteLine($"Введите число от {min} до {max}.");
        }
    }

    // Исключения с именем параметра добавляют к сообщению « (Parameter '...')», игроку оно не нужно.
    private static string CleanMessage(string message)
    {
        int index = message.IndexOf(" (Parameter", StringComparison.Ordinal);
        return index >= 0 ? message[..index] : message;
    }
}