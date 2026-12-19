using System.Drawing;
using BlackWater.Core.Engine;
using BlackWater.Core.Model;
using BlackWater.Core.Persistence;
using BlackWater.Core.Story;

namespace BlackWater.WinForms;

/// <summary>
/// Главное окно: новая игра, продолжение из сохранения, выход.
/// Окна создания персонажа и игры открываются поверх него как диалоги.
/// </summary>
public class MainMenuForm : Form
{
    private const string Caption = "Чёрная вода";

    private static readonly Color ColorBack = Color.FromArgb(24, 20, 18);
    private static readonly Color ColorText = Color.FromArgb(230, 220, 205);
    private static readonly Color ColorButton = Color.FromArgb(58, 44, 36);
    private static readonly Color ColorAccent = Color.FromArgb(140, 90, 55);

    private readonly StoryData _story;
    private readonly SaveManager _saves;
    private readonly SceneImages _images;

    private readonly Button _continueButton = new();
    private Control? _menuView;
    private GameForm? _gameView;
    private CharacterForm? _characterView;

    /// <summary>Создаёт главное окно.</summary>
    /// <param name="story">Загруженный сюжет.</param>
    /// <param name="saves">Менеджер сохранений.</param>
    /// <param name="images">Хранилище иллюстраций.</param>
    public MainMenuForm(StoryData story, SaveManager saves, SceneImages images)
    {
        ArgumentNullException.ThrowIfNull(story);
        ArgumentNullException.ThrowIfNull(saves);
        ArgumentNullException.ThrowIfNull(images);

        _story = story;
        _saves = saves;
        _images = images;

        BuildUi();
        RefreshContinueButton();
    }

    private void BuildUi()
    {
        Text = Caption;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 620);
        MinimumSize = new Size(800, 560);
        BackColor = ColorBack;
        BackgroundImage = _images.Get("main_menu");
        BackgroundImageLayout = ImageLayout.Stretch;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        _menuView = layout;
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 62));

        var title = new Label
        {
            Text = "ЧЁРНАЯ ВОДА",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Georgia", 40f, FontStyle.Bold),
            ForeColor = ColorText,
            BackColor = Color.Transparent
        };

        var menu = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoSize = true,
            Anchor = AnchorStyles.None,
            BackColor = Color.Transparent
        };

        var newGame = CreateMenuButton("Новая игра", (_, _) => StartNewGame());
        _continueButton.Text = "Продолжить";
        StyleMenuButton(_continueButton);
        _continueButton.Click += (_, _) => ContinueGame();
        var exit = CreateMenuButton("Выход", (_, _) => Close());

        menu.Controls.Add(newGame);
        menu.Controls.Add(_continueButton);
        menu.Controls.Add(exit);

        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(menu, 0, 1);
        Controls.Add(layout);
    }

    private Button CreateMenuButton(string text, EventHandler onClick)
    {
        var button = new Button { Text = text };
        StyleMenuButton(button);
        button.Click += onClick;
        return button;
    }

    private static void StyleMenuButton(Button button)
    {
        button.Size = new Size(320, 54);
        button.Margin = new Padding(0, 0, 0, 12);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = ColorAccent;
        button.BackColor = ColorButton;
        button.ForeColor = ColorText;
        button.Font = new Font("Segoe UI", 13f);
        button.UseVisualStyleBackColor = false;
        button.Cursor = Cursors.Hand;
    }

    private void RefreshContinueButton() => _continueButton.Enabled = _saves.HasSave;

    private Game CreateGame(GameState state) =>
        new Game(_story, new CheckService(new RandomDice()), state);

    private void StartNewGame()
    {
        _menuView!.Visible = false;
        _characterView?.Dispose();
        _characterView = new CharacterForm();
        _characterView.PlayerCreated += OnPlayerCreated;
        Controls.Add(_characterView);
        _characterView.Show();
        _characterView.BringToFront();
    }

    private void OnPlayerCreated(Player player)
    {
        if (_characterView is { } character)
        {
            character.PlayerCreated -= OnPlayerCreated;
            Controls.Remove(character);
            character.Dispose();
        }

        _characterView = null;
        ShowGame(CreateGame(new GameState(player, _story.StartSceneId)));
    }

    private void ContinueGame()
    {
        var state = _saves.TryLoad(out string? error);
        if (state is null)
        {
            MessageBox.Show(this, error ?? "Сохранение недоступно.", Caption,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            RefreshContinueButton();
            return;
        }

        Game game;
        try
        {
            game = CreateGame(state);
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(this, $"Сохранение не подходит к сюжету: {ex.Message}", Caption,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ShowGame(game);
    }

    private void ShowGame(Game game)
    {
        _menuView!.Visible = false;
        _gameView?.Dispose();
        _gameView = new GameForm(game, _saves, _images);
        _gameView.ReturnedToMenu += OnGameReturnedToMenu;
        Controls.Add(_gameView);
        _gameView.Show();
        _gameView.BringToFront();
    }

    private void OnGameReturnedToMenu(DialogResult result)
    {
        if (_gameView is { } gameForm)
        {
            gameForm.ReturnedToMenu -= OnGameReturnedToMenu;
            Controls.Remove(gameForm);
            gameForm.Dispose();
        }

        _gameView = null;
        _menuView!.Visible = true;
        _menuView.BringToFront();
        RefreshContinueButton();
        if (result == DialogResult.Retry)
            StartNewGame();
    }
}
