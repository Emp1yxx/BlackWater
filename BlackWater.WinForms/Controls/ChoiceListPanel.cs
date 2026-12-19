using System.Drawing;

namespace BlackWater.WinForms;

/// <summary>Показывает доступные действия и сообщает индекс выбранного пункта.</summary>
public sealed class ChoiceListPanel : FlowLayoutPanel
{
    private static readonly Color ColorText = Color.FromArgb(230, 220, 205);
    private static readonly Color ColorButton = Color.FromArgb(58, 44, 36);
    private static readonly Color ColorAccent = Color.FromArgb(140, 90, 55);
    private static readonly Color ColorHover = Color.FromArgb(82, 59, 44);
    private static readonly Font ButtonFont = new("Segoe UI", 11f);

    public event EventHandler<int>? ChoiceSelected;

    public ChoiceListPanel()
    {
        Dock = DockStyle.Fill;
        FlowDirection = FlowDirection.TopDown;
        WrapContents = false;
        AutoScroll = true;
        Padding = new Padding(12);
        BackColor = Color.FromArgb(38, 31, 27);
        Resize += (_, _) => ResizeButtons();
    }

    /// <summary>Заменяет список действий актуальными пунктами.</summary>
    public void SetChoices(IReadOnlyList<string> choices)
    {
        ArgumentNullException.ThrowIfNull(choices);
        Controls.Clear();

        for (int i = 0; i < choices.Count; i++)
        {
            int index = i;
            var button = new Button
            {
                Text = $"{i + 1}. {choices[i]}",
                Height = 44,
                Margin = new Padding(0, 0, 0, 6),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(12, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = ColorButton,
                ForeColor = ColorText,
                Font = ButtonFont,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderColor = ColorAccent;
            button.FlatAppearance.MouseOverBackColor = ColorHover;
            button.FlatAppearance.MouseDownBackColor = ColorAccent;
            button.Click += (_, _) => ChoiceSelected?.Invoke(this, index);
            Controls.Add(button);
        }

        ResizeButtons();
    }

    private void ResizeButtons()
    {
        int width = Math.Max(120, ClientSize.Width - Padding.Horizontal - SystemInformation.VerticalScrollBarWidth);
        foreach (Control control in Controls)
            control.Width = width;
    }
}
