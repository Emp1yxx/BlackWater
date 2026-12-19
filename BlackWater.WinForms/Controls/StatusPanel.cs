using System.Drawing;
using BlackWater.Core.Model;

namespace BlackWater.WinForms;

/// <summary>Показывает характеристики, инвентарь и текущую помеху персонажа.</summary>
public sealed class StatusPanel : UserControl
{
    private static readonly Color ColorPanel = Color.FromArgb(38, 31, 27);
    private static readonly Color ColorText = Color.FromArgb(230, 220, 205);
    private static readonly Color ColorAccent = Color.FromArgb(140, 90, 55);
    private readonly RichTextBox _status = new();

    public StatusPanel()
    {
        Dock = DockStyle.Fill;
        BackColor = ColorPanel;
        Padding = new Padding(12);
        _status.Dock = DockStyle.Fill;
        _status.ReadOnly = true;
        _status.BorderStyle = BorderStyle.None;
        _status.BackColor = ColorPanel;
        _status.ForeColor = ColorText;
        _status.Font = new Font("Segoe UI", 10.5f);
        _status.ScrollBars = RichTextBoxScrollBars.Vertical;
        _status.DetectUrls = false;
        _status.TabStop = false;
        Controls.Add(_status);
    }

    /// <summary>Обновляет отображаемые данные персонажа.</summary>
    public void UpdatePlayer(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);
        var lines = new List<string> { "ПЕРСОНАЖ" };
        lines.AddRange(TextFormatter.StatLines(player));
        lines.Add(string.Empty);
        lines.Add("ИНВЕНТАРЬ");
        lines.Add(TextFormatter.InventoryText(player));

        if (player.Penalty > 0)
        {
            lines.Add(string.Empty);
            lines.Add($"Помеха: −{player.Penalty} к следующей проверке");
        }

        _status.Text = string.Join(Environment.NewLine, lines);
    }
}
