using System.Drawing;
using BlackWater.Core.Model;

namespace BlackWater.WinForms;

/// <summary>
/// Окно создания персонажа: три счётчика и подсказка «осталось очков».
/// Итоговую проверку правил делает <see cref="Core.Model.Player.DistributePoints"/>, а не это окно.
/// </summary>
public class CharacterForm : Form
{
    // Только для подсказки на экране. Настоящее правило проверяет Player.
    private const int TotalPoints = 3;
    private const int MaxPerStat = 2;

    private static readonly Color ColorBack = Color.FromArgb(24, 20, 18);
    private static readonly Color ColorText = Color.FromArgb(230, 220, 205);
    private static readonly Color ColorOk = Color.FromArgb(120, 190, 120);
    private static readonly Color ColorFail = Color.FromArgb(215, 100, 90);
    private static readonly Color ColorButton = Color.FromArgb(58, 44, 36);

    private readonly NumericUpDown _strength = CreateCounter();
    private readonly NumericUpDown _dexterity = CreateCounter();
    private readonly NumericUpDown _will = CreateCounter();
    private readonly Label _remaining = new();
    private readonly Button _start = new();

    /// <summary>Созданный персонаж. Заполнен, если окно закрыто кнопкой «Начать».</summary>
    public Player? Player { get; private set; }

    /// <summary>Создаёт окно.</summary>
    public CharacterForm()
    {
        TopLevel = false;
        FormBorderStyle = FormBorderStyle.None;
        Dock = DockStyle.Fill;
        BuildUi();
        UpdateRemaining();
    }

    public event Action<Player>? PlayerCreated;

    private static NumericUpDown CreateCounter() => new()
    {
        Minimum = 0,
        Maximum = MaxPerStat,
        Width = 80,
        Font = new Font("Segoe UI", 14f),
        TextAlign = HorizontalAlignment.Center,
        ReadOnly = true
    };

    private void BuildUi()
    {
        Text = "Создание наёмника";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(440, 360);
        BackColor = ColorBack;
        ForeColor = ColorText;

        var title = new Label
        {
            Text = "Распредели 3 очка\n(не больше 2 в одну характеристику)",
            Dock = DockStyle.Top,
            Height = 80,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Georgia", 13f)
        };

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 150,
            ColumnCount = 2,
            RowCount = 3,
            Padding = new Padding(60, 10, 60, 10)
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));

        AddRow(grid, 0, TextFormatter.StatName(Stat.Strength), _strength);
        AddRow(grid, 1, TextFormatter.StatName(Stat.Dexterity), _dexterity);
        AddRow(grid, 2, TextFormatter.StatName(Stat.Will), _will);

        _remaining.Dock = DockStyle.Top;
        _remaining.Height = 50;
        _remaining.TextAlign = ContentAlignment.MiddleCenter;
        _remaining.Font = new Font("Segoe UI", 12f, FontStyle.Bold);

        _start.Text = "Начать";
        _start.Dock = DockStyle.Bottom;
        _start.Height = 56;
        _start.FlatStyle = FlatStyle.Flat;
        _start.BackColor = ColorButton;
        _start.ForeColor = ColorText;
        _start.Font = new Font("Segoe UI", 12f);
        _start.UseVisualStyleBackColor = false;
        _start.Click += OnStartClick;

        foreach (var counter in new[] { _strength, _dexterity, _will })
            counter.ValueChanged += (_, _) => UpdateRemaining();

        // Порядок добавления важен для Dock: сверху вниз в обратном порядке.
        Controls.Add(_start);
        Controls.Add(_remaining);
        Controls.Add(grid);
        Controls.Add(title);
        AcceptButton = _start;
    }

    private static void AddRow(TableLayoutPanel grid, int row, string caption, NumericUpDown counter)
    {
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
        grid.Controls.Add(new Label
        {
            Text = caption,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Segoe UI", 14f)
        }, 0, row);
        grid.Controls.Add(counter, 1, row);
    }

    private void UpdateRemaining()
    {
        int sum = (int)(_strength.Value + _dexterity.Value + _will.Value);
        int rest = TotalPoints - sum;

        _remaining.Text = $"Осталось очков: {rest}";
        _remaining.ForeColor = rest == 0 ? ColorOk : rest < 0 ? ColorFail : ColorText;
        _start.Enabled = rest == 0;
    }

    private void OnStartClick(object? sender, EventArgs e)
    {
        try
        {
            var player = new Player();
            player.DistributePoints((int)_strength.Value, (int)_dexterity.Value, (int)_will.Value);

            Player = player;
            Hide();
            PlayerCreated?.Invoke(player);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(this, TextFormatter.CleanMessage(ex.Message), "Чёрная вода",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
