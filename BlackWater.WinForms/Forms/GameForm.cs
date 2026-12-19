using System.Drawing;
using BlackWater.Core.Engine;
using BlackWater.Core.Persistence;

namespace BlackWater.WinForms;

/// <summary>
/// Игровой экран: иллюстрация сцены, текст, кнопки выбора и панель состояния персонажа.
/// Правил игры здесь нет: окно только показывает то, что отдаёт <see cref="Game"/>,
/// и передаёт ему выбор игрока.
/// </summary>
/// <remarks>
/// Результат диалога: <see cref="DialogResult.Retry"/> означает «начать заново»,
/// любой другой означает возврат в главное меню.
/// </remarks>
public class GameForm : Form
{
    private const string Caption = "Чёрная вода";

    private static readonly Color ColorBack = Color.FromArgb(24, 20, 18);
    private static readonly Color ColorPanel = Color.FromArgb(38, 31, 27);
    private static readonly Color ColorText = Color.FromArgb(230, 220, 205);
    private static readonly Color ColorNote = Color.FromArgb(165, 155, 140);
    private static readonly Color ColorOk = Color.FromArgb(120, 190, 120);
    private static readonly Color ColorFail = Color.FromArgb(215, 100, 90);
    private static readonly Color ColorButton = Color.FromArgb(58, 44, 36);
    private static readonly Color ColorAccent = Color.FromArgb(140, 90, 55);

    private readonly Game _game;
    private readonly SaveManager _saves;
    private readonly SceneImages _images;

    private readonly Font _storyFont = new("Georgia", 13f);
    private readonly Font _buttonFont = new("Segoe UI", 11f);

    private readonly PictureBox _picture = new();
    private readonly RichTextBox _story = new();
    private readonly ChoiceListPanel _choices = new();
    private readonly StatusPanel _status = new();
    private readonly Button _menuButton = new();

    private bool _busy;
    private bool _saveWarningShown;

    /// <summary>Создаёт игровое окно.</summary>
    /// <param name="game">Игра: новая или восстановленная из сохранения.</param>
    /// <param name="saves">Менеджер сохранений.</param>
    /// <param name="images">Хранилище иллюстраций.</param>
    public GameForm(Game game, SaveManager saves, SceneImages images)
    {
        ArgumentNullException.ThrowIfNull(game);
        ArgumentNullException.ThrowIfNull(saves);
        ArgumentNullException.ThrowIfNull(images);

        _game = game;
        _saves = saves;
        _images = images;

        BuildUi();
        ShowScene(null);
    }

    // ---------- Построение окна ----------

    private void BuildUi()
    {
        Text = Caption;
        StartPosition = FormStartPosition.CenterParent;
        TopLevel = false;
        FormBorderStyle = FormBorderStyle.None;
        Dock = DockStyle.Fill;
        ClientSize = new Size(1000, 620);
        MinimumSize = new Size(0, 0);
        BackColor = ColorBack;
        KeyPreview = true;
        KeyDown += OnKeyDown;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = ColorBack
        };
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 22));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 30));

        _picture.Dock = DockStyle.Fill;
        _picture.SizeMode = PictureBoxSizeMode.Zoom;
        _picture.BackColor = Color.Black;
        _picture.Margin = new Padding(10, 8, 10, 6);

        _story.Dock = DockStyle.Fill;
        _story.ReadOnly = true;
        _story.BorderStyle = BorderStyle.None;
        _story.BackColor = ColorPanel;
        _story.ForeColor = ColorText;
        _story.Font = _storyFont;
        _story.DetectUrls = false;
        _story.TabStop = false;
        _story.Margin = new Padding(0);
        _story.Padding = new Padding(12);

        var bottom = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = ColorBack,
            Margin = new Padding(0)
        };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        bottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bottom.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));

        _choices.ChoiceSelected += OnChoiceSelected;

        _menuButton.Text = "В меню";
        _menuButton.Dock = DockStyle.Fill;
        _menuButton.Margin = new Padding(8, 2, 8, 4);
        StyleButton(_menuButton);
        _menuButton.Click += (_, _) => ReturnToMenu();

        bottom.Controls.Add(_choices, 0, 0);
        bottom.SetRowSpan(_choices, 2);
        bottom.Controls.Add(_status, 1, 0);
        bottom.Controls.Add(_menuButton, 1, 1);

        root.Controls.Add(_picture, 0, 0);
        root.Controls.Add(_story, 0, 1);
        root.Controls.Add(bottom, 0, 2);
        Controls.Add(root);
    }

    private void StyleButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = ColorAccent;
        button.BackColor = ColorButton;
        button.ForeColor = ColorText;
        button.Font = _buttonFont;
        button.UseVisualStyleBackColor = false;
        button.Cursor = Cursors.Hand;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(82, 59, 44);
        button.FlatAppearance.MouseDownBackColor = ColorAccent;
    }

    // ---------- Показ сцены ----------

    private void ShowScene(TurnResult? result)
    {
        string imageId = _game.State.SceneId switch
        {
            "forest" when _game.State.Player.HasItem("doll") => "forest_nodoll",
            "hut" when _game.State.Player.HasItem("note") => "hut_nonote",
            _ => _game.State.SceneId
        };
        _picture.Image = _images.Get(imageId);

        _story.Clear();
        if (result is not null)
        {
            if (result.Check is { } check)
                AppendLine(TextFormatter.FormatCheck(check), check.Success ? ColorOk : ColorFail);

            AppendLine(result.Text, ColorText);

            foreach (string message in result.Messages)
                AppendLine($"[{message}]", ColorNote);

            AppendLine(string.Empty, ColorText);
            AppendLine("———", ColorNote);
            AppendLine(string.Empty, ColorText);
        }

        AppendLine(_game.CurrentText, ColorText);
        _story.SelectionStart = 0;
        _story.ScrollToCaret();

        BuildChoiceButtons();
        UpdateStatus();
    }

    private void OnChoiceSelected(object? sender, int index)
    {
        if (_game.IsFinished)
        {
            FinishDialog(index == 0 ? DialogResult.Retry : DialogResult.OK);
            return;
        }

        OnChoose(index);
    }

    private void AppendLine(string text, Color color)
    {
        _story.SelectionStart = _story.TextLength;
        _story.SelectionLength = 0;
        _story.SelectionColor = color;
        _story.AppendText(text + Environment.NewLine);
    }

    private void BuildChoiceButtons()
    {
        // Кнопка, по которой только что нажали, ещё обрабатывает событие, поэтому
        // старые кнопки освобождаются чуть позже, а не прямо здесь.
        if (_game.IsFinished)
        {
            _choices.SetChoices(new[] { "Начать заново", "В меню" });
        }
        else
        {
            _choices.SetChoices(_game.GetAvailableChoices());
        }
    }

    private void UpdateStatus()
    {
        _status.UpdatePlayer(_game.State.Player);
    }

    // ---------- Ход игры ----------

    private void OnChoose(int index)
    {
        if (_busy) return;
        _busy = true;

        try
        {
            TurnResult result;
            try
            {
                result = _game.Choose(index);
            }
            catch (Exception ex) when (ex is InvalidOperationException or ArgumentOutOfRangeException)
            {
                MessageBox.Show(this, $"Ошибка в игре: {ex.Message}", Caption,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                FinishDialog(DialogResult.Abort);
                return;
            }

            PersistProgress();
            ShowScene(result);
        }
        finally
        {
            _busy = false;
        }
    }

    private void FinishDialog(DialogResult result)
    {
        DialogResult = result;
        ReturnToMenu();
    }

    private void ReturnToMenu()
    {
        Hide();
        ReturnedToMenu?.Invoke(DialogResult);
    }

    public event Action<DialogResult>? ReturnedToMenu;

    /// <summary>После каждого хода сохраняет игру, а после концовки удаляет сохранение.</summary>
    private void PersistProgress()
    {
        try
        {
            if (_game.IsFinished) _saves.Delete();
            else _saves.Save(_game.State);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            if (_saveWarningShown) return;
            _saveWarningShown = true;

            MessageBox.Show(this, $"Не удалось сохранить игру: {ex.Message}", Caption,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        int number = e.KeyCode switch
        {
            >= Keys.D1 and <= Keys.D9 => e.KeyCode - Keys.D0,
            >= Keys.NumPad1 and <= Keys.NumPad9 => e.KeyCode - Keys.NumPad0,
            _ => 0
        };

        if (number == 0 || _busy || number > _choices.Controls.Count) return;

        if (_choices.Controls[number - 1] is Button { Enabled: true } button)
        {
            button.PerformClick();
            e.Handled = true;
        }
    }

    // ---------- Закрытие окна ----------

    /// <summary>Закрытие окна крестиком тоже сохраняет игру, если она не окончена.</summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);

        if (!_game.IsFinished)
            PersistProgress();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _storyFont.Dispose();
            _buttonFont.Dispose();
        }

        base.Dispose(disposing);
    }
}
