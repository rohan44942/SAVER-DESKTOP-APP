using System.Drawing.Drawing2D;

namespace MorningSavers.Utilities;

public class ModernCard : Panel
{
    public int Radius { get; set; } = LayoutHelpers.CardRadius;
    public Color BorderColor { get; set; } = ModernTheme.Border;
    public bool DrawShadow { get; set; } = true;

    public ModernCard()
    {
        DoubleBuffered = true;
        Padding = new Padding(LayoutHelpers.CardPadding);
        Margin = new Padding(LayoutHelpers.CardMargin / 2);
        BackColor = ModernTheme.Card;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 4 || Height < 4)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = ClientRectangle;
        bounds.Width -= 1;
        bounds.Height -= 1;

        if (DrawShadow)
        {
            using var shadowBrush = new SolidBrush(Color.FromArgb(18, 0, 0, 0));
            using var shadowPath = RoundedRect(new Rectangle(bounds.X + 2, bounds.Y + 3, bounds.Width - 2, bounds.Height - 2), Radius);
            e.Graphics.FillPath(shadowBrush, shadowPath);
        }

        using var path = RoundedRect(bounds, Radius);
        using var fill = new SolidBrush(BackColor);
        using var border = new Pen(BorderColor);
        e.Graphics.FillPath(fill, path);
        e.Graphics.DrawPath(border, path);
    }

    public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        var safeRadius = Math.Max(1, Math.Min(radius, Math.Min(bounds.Width, bounds.Height) / 2));
        var diameter = safeRadius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}

public sealed class ModernButton : Button
{
    public int Radius { get; set; } = 12;
    public Color NormalColor { get; set; } = ModernTheme.Primary;
    public Color HoverColor { get; set; } = Color.FromArgb(96, 165, 250);
    public Color PressedColor { get; set; } = Color.FromArgb(37, 99, 235);
    private bool _hovered;
    private bool _pressed;

    public ModernButton()
    {
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        MinimumSize = new Size(0, 42);
        Padding = new Padding(16, 8, 16, 8);
        Font = ModernTheme.BodyFont;
        ForeColor = Color.White;
        BackColor = NormalColor;
    }

    protected override void OnMouseEnter(EventArgs e) { _hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hovered = false; _pressed = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs mevent) { _pressed = true; Invalidate(); base.OnMouseDown(mevent); }
    protected override void OnMouseUp(MouseEventArgs mevent) { _pressed = false; Invalidate(); base.OnMouseUp(mevent); }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        if (Width < 4 || Height < 4)
        {
            return;
        }

        pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var color = _pressed ? PressedColor : _hovered ? HoverColor : NormalColor;
        using var path = ModernCard.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
        using var fill = new SolidBrush(color);
        pevent.Graphics.FillPath(fill, path);
        TextRenderer.DrawText(pevent.Graphics, Text, Font, ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

public sealed class ToggleSwitch : Control
{
    public event EventHandler? CheckedChanged;
    private bool _checked;

    public bool Checked
    {
        get => _checked;
        set
        {
            if (_checked == value) return;
            _checked = value;
            CheckedChanged?.Invoke(this, EventArgs.Empty);
            Invalidate();
        }
    }

    public ToggleSwitch()
    {
        MinimumSize = new Size(52, 30);
        Size = MinimumSize;
        Cursor = Cursors.Hand;
        DoubleBuffered = true;
        Anchor = AnchorStyles.None;
    }

    protected override void OnClick(EventArgs e)
    {
        Checked = !Checked;
        base.OnClick(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 24 || Height < 16)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var track = new SolidBrush(Checked ? ModernTheme.Primary : Color.FromArgb(71, 85, 105));
        using var knob = new SolidBrush(Color.White);
        using var trackPath = ModernCard.RoundedRect(new Rectangle(0, 2, Width - 1, Height - 5), 14);
        e.Graphics.FillPath(track, trackPath);
        var x = Checked ? Width - 27 : 5;
        e.Graphics.FillEllipse(knob, x, 6, 20, 20);
    }
}

public sealed class CircularProgressControl : Control
{
    public const int MinDiameter = 180;
    public const int MaxDiameter = 300;

    public int Completed { get; set; }
    public int Total { get; set; } = 6;
    public bool DarkMode { get; set; } = true;

    public CircularProgressControl()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        DoubleBuffered = true;
        BackColor = Color.Transparent;
        MinimumSize = new Size(MinDiameter, MinDiameter);
        MaximumSize = new Size(MaxDiameter, MaxDiameter);
        Size = new Size(220, 220);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 80 || Height < 80)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var diameter = Math.Clamp(Math.Min(Width, Height) - 8, MinDiameter, MaxDiameter);
        var rect = new Rectangle((Width - diameter) / 2, (Height - diameter) / 2, diameter, diameter);
        var pct = Total == 0 ? 0 : Completed / (float)Total;
        var penWidth = Math.Max(10, diameter / 14);
        using var basePen = new Pen(Color.FromArgb(55, 100, 116, 139), penWidth) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        using var progressPen = new Pen(ModernTheme.Success, penWidth) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        e.Graphics.DrawArc(basePen, rect, -90, 360);
        e.Graphics.DrawArc(progressPen, rect, -90, 360 * pct);

        var text = $"{(int)Math.Round(pct * 100)}%";
        var sub = $"{Completed} / {Total} completed";
        var textRect = new Rectangle(rect.Left, rect.Top, rect.Width, rect.Height - 20);
        TextRenderer.DrawText(e.Graphics, text, ModernTheme.TitleFont, textRect, ModernTheme.Fore(DarkMode), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        var subRect = new Rectangle(rect.Left, rect.Top + rect.Height / 2 + 8, rect.Width, 28);
        TextRenderer.DrawText(e.Graphics, sub, ModernTheme.SmallFont, subRect, ModernTheme.Muted(DarkMode), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}

public sealed class DashboardCard : ModernCard
{
    private readonly TableLayoutPanel _layout = new();
    private readonly Label _title;
    private readonly Label _value;
    private readonly Label _caption;

    public DashboardCard()
    {
        MinimumSize = new Size(160, 112);
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Margin = new Padding(LayoutHelpers.CardMargin / 2);

        _layout.Dock = DockStyle.Top;
        _layout.AutoSize = true;
        _layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _layout.ColumnCount = 1;
        _layout.RowCount = 3;
        _layout.BackColor = Color.Transparent;
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _title = LayoutHelpers.SafeLabel(string.Empty, ModernTheme.SmallFont, ModernTheme.SecondaryText);
        _value = LayoutHelpers.SafeLabel(string.Empty, ModernTheme.TitleFont, ModernTheme.Text);
        _caption = LayoutHelpers.SafeLabel(string.Empty, ModernTheme.SmallFont, ModernTheme.SecondaryText, wrap: true);

        _layout.Controls.Add(_title, 0, 0);
        _layout.Controls.Add(_value, 0, 1);
        _layout.Controls.Add(_caption, 0, 2);
        Controls.Add(_layout);
    }

    public void SetContent(string title, string value, string caption, bool darkMode)
    {
        BackColor = ModernTheme.CardBack(darkMode);
        _title.Text = title;
        _title.ForeColor = ModernTheme.Muted(darkMode);
        _value.Text = value;
        _value.ForeColor = ModernTheme.Fore(darkMode);
        _caption.Text = caption;
        _caption.ForeColor = ModernTheme.Muted(darkMode);
        PerformLayout();
    }
}

public sealed class HabitCard : ModernCard
{
    public event EventHandler<bool>? Toggled;

    private readonly TableLayoutPanel _layout = new();
    private readonly Label _name;
    private readonly Label _description;
    private readonly Label _status;
    private readonly ToggleSwitch _toggle = new();
    private bool _suppress;

    public string HabitName { get; private set; } = string.Empty;

    public HabitCard()
    {
        Padding = new Padding(LayoutHelpers.CardPadding, 16, LayoutHelpers.CardPadding, 28);
        MinimumSize = new Size(280, 128);
        Margin = new Padding(0);
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        _layout.Dock = DockStyle.Top;
        _layout.ColumnCount = 2;
        _layout.RowCount = 3;
        _layout.BackColor = Color.Transparent;
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _name = LayoutHelpers.SafeLabel(string.Empty, ModernTheme.H2Font, ModernTheme.Text);
        _description = LayoutHelpers.SafeLabel(string.Empty, ModernTheme.BodyFont, ModernTheme.SecondaryText, wrap: true);
        _status = LayoutHelpers.SafeLabel(string.Empty, ModernTheme.SmallFont, ModernTheme.SecondaryText);
        _status.Margin = new Padding(0, 2, 0, 0);

        _layout.Controls.Add(_name, 0, 0);
        _layout.Controls.Add(_toggle, 1, 0);
        _layout.SetRowSpan(_toggle, 3);
        _layout.Controls.Add(_description, 0, 1);
        _layout.SetColumnSpan(_description, 1);
        _layout.Controls.Add(_status, 0, 2);
        _layout.SetColumnSpan(_status, 1);

        _toggle.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        _toggle.Margin = new Padding(8, 4, 0, 0);
        _toggle.CheckedChanged += (_, _) =>
        {
            if (!_suppress) Toggled?.Invoke(this, _toggle.Checked);
        };

        Controls.Add(_layout);
        Resize += (_, _) => SyncTextWidths();
    }

    public void Bind(string name, string description, bool completed, string status, bool darkMode)
    {
        HabitName = name;
        BackColor = completed ? Color.FromArgb(28, 55, 49) : ModernTheme.CardBack(darkMode);
        BorderColor = completed ? Color.FromArgb(90, 34, 197, 94) : ModernTheme.Border;
        _name.Text = completed ? $"{name}  [done]" : name;
        _name.ForeColor = ModernTheme.Fore(darkMode);
        _description.Text = description;
        _description.ForeColor = ModernTheme.Muted(darkMode);
        _status.Text = status;
        _status.ForeColor = completed ? ModernTheme.Success : ModernTheme.Muted(darkMode);
        _suppress = true;
        _toggle.Checked = completed;
        _suppress = false;
        SyncTextWidths();
        PerformLayout();
    }

    private void SyncTextWidths()
    {
        var textWidth = Math.Max(120, ClientSize.Width - Padding.Horizontal - _toggle.Width - 24);
        LayoutHelpers.ConstrainLabelWidth(_name, textWidth);
        LayoutHelpers.ConstrainLabelWidth(_description, textWidth);
        LayoutHelpers.ConstrainLabelWidth(_status, textWidth);
    }
}

public sealed class NavigationSidebar : Panel
{
    public event EventHandler<string>? PageSelected;

    private readonly Panel _header = new();
    private readonly Label _title = new();
    private readonly ModernButton _collapseButton = new() { Text = "«", Width = 36, NormalColor = Color.FromArgb(55, 65, 81) };
    private readonly FlowLayoutPanel _items = new();
    private readonly Dictionary<string, NavigationItem> _buttons = new();
    private readonly System.Windows.Forms.Timer _animationTimer = new();
    private bool _darkMode = true;
    private string _active = "Dashboard";
    private bool _collapsed;
    private int _animationTarget;
    private int _animationStart;
    private int _animationStep;

    public bool Collapsed => _collapsed;

    public NavigationSidebar()
    {
        Width = LayoutHelpers.SidebarExpandedWidth;
        MinimumSize = new Size(LayoutHelpers.SidebarExpandedWidth, 0);
        MaximumSize = new Size(LayoutHelpers.SidebarExpandedWidth, 10_000);
        Dock = DockStyle.Left;
        Padding = new Padding(12, 16, 12, 16);

        _header.Dock = DockStyle.Top;
        _header.Height = 48;
        _header.BackColor = Color.Transparent;

        _title.Text = "SAVERS";
        _title.Font = ModernTheme.BodyFont;
        _title.ForeColor = ModernTheme.Text;
        _title.AutoEllipsis = false;
        _title.AutoSize = false;
        _title.Dock = DockStyle.Fill;
        _title.TextAlign = ContentAlignment.MiddleLeft;
        _title.Padding = new Padding(0, 0, 4, 0);

        _collapseButton.Dock = DockStyle.Right;
        _collapseButton.Click += (_, _) => ToggleCollapsed();

        _header.Controls.Add(_title);
        _header.Controls.Add(_collapseButton);

        _items.Dock = DockStyle.Fill;
        _items.FlowDirection = FlowDirection.TopDown;
        _items.WrapContents = false;
        _items.AutoScroll = true;
        _items.BackColor = Color.Transparent;
        _items.Padding = new Padding(0, 8, 0, 0);

        Controls.Add(_items);
        Controls.Add(_header);

        _animationTimer.Interval = 16;
        _animationTimer.Tick += (_, _) => AnimateStep();

        foreach (var item in new[] { "Dashboard", "Habits", "Journal", "History", "Statistics", "Settings" })
        {
            AddItem(item);
        }
    }

    public void Apply(bool darkMode)
    {
        _darkMode = darkMode;
        BackColor = ModernTheme.SurfaceBack(darkMode);
        _title.ForeColor = ModernTheme.Fore(darkMode);
        foreach (var item in _buttons.Keys.ToList())
        {
            PaintButton(item);
        }
    }

    public void SetActive(string page)
    {
        _active = page;
        foreach (var item in _buttons.Keys.ToList())
        {
            PaintButton(item);
        }
    }

    public void ToggleCollapsed()
    {
        _collapsed = !_collapsed;
        _animationStart = Width;
        _animationTarget = _collapsed ? LayoutHelpers.SidebarCollapsedWidth : LayoutHelpers.SidebarExpandedWidth;
        _animationStep = _collapsed ? -8 : 8;
        _collapseButton.Text = _collapsed ? "»" : "«";
        ApplyCollapsedState(animate: false);
        _animationTimer.Start();
    }

    private void AnimateStep()
    {
        var next = Width + _animationStep;
        if (_collapsed && next <= _animationTarget || !_collapsed && next >= _animationTarget)
        {
            Width = _animationTarget;
            MinimumSize = new Size(_animationTarget, 0);
            MaximumSize = new Size(_animationTarget, 10_000);
            _animationTimer.Stop();
            ApplyCollapsedState(animate: false);
            return;
        }

        Width = next;
        MinimumSize = new Size(next, 0);
        MaximumSize = new Size(next, 10_000);
        ApplyCollapsedState(animate: true);
    }

    private void ApplyCollapsedState(bool animate)
    {
        _title.Visible = !_collapsed;
        foreach (var button in _buttons.Values)
        {
            button.Collapsed = _collapsed;
            button.Width = _collapsed ? LayoutHelpers.SidebarCollapsedWidth - 28 : LayoutHelpers.SidebarExpandedWidth - 28;
            if (!animate) button.Invalidate();
        }
    }

    private void AddItem(string text)
    {
        var button = new NavigationItem(text)
        {
            Width = LayoutHelpers.SidebarExpandedWidth - 28,
            Height = 44,
            Margin = new Padding(0, 4, 0, 4)
        };
        button.Click += (_, _) => PageSelected?.Invoke(this, text);
        _buttons[text] = button;
        _items.Controls.Add(button);
    }

    private void PaintButton(string item)
    {
        var button = _buttons[item];
        button.Active = _active == item;
        button.DarkMode = _darkMode;
        button.Invalidate();
    }
}

public sealed class NavigationItem : Control
{
    private bool _hovered;

    public string PageName { get; }
    public bool Active { get; set; }
    public bool DarkMode { get; set; } = true;
    public bool Collapsed { get; set; }

    public NavigationItem(string pageName)
    {
        PageName = pageName;
        Cursor = Cursors.Hand;
        DoubleBuffered = true;
        Font = ModernTheme.BodyFont;
        MinimumSize = new Size(44, 44);
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var fill = Active ? ModernTheme.Primary : _hovered ? ModernTheme.CardHover : ModernTheme.SurfaceBack(DarkMode);
        using var background = new SolidBrush(fill);
        using var path = ModernCard.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 12);
        e.Graphics.FillPath(background, path);

        var iconRect = new Rectangle(Collapsed ? (Width - 20) / 2 : 14, 12, 20, 20);
        var color = Active ? Color.White : ModernTheme.Muted(DarkMode);
        using var pen = new Pen(color, 2) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        using var brush = new SolidBrush(color);
        DrawIcon(e.Graphics, pen, brush, iconRect);

        if (!Collapsed)
        {
            TextRenderer.DrawText(
                e.Graphics,
                PageName,
                Font,
                new Rectangle(44, 0, Width - 52, Height),
                color,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis);
        }
    }

    private void DrawIcon(Graphics graphics, Pen pen, Brush brush, Rectangle r)
    {
        switch (PageName)
        {
            case "Dashboard":
                graphics.DrawRectangle(pen, r.Left, r.Top, 7, 7);
                graphics.DrawRectangle(pen, r.Left + 11, r.Top, 7, 7);
                graphics.DrawRectangle(pen, r.Left, r.Top + 11, 7, 7);
                graphics.DrawRectangle(pen, r.Left + 11, r.Top + 11, 7, 7);
                break;
            case "Habits":
                graphics.DrawLine(pen, r.Left + 3, r.Top + 10, r.Left + 8, r.Top + 15);
                graphics.DrawLine(pen, r.Left + 8, r.Top + 15, r.Right - 3, r.Top + 4);
                break;
            case "Journal":
                graphics.DrawLine(pen, r.Left + 4, r.Top + 4, r.Right - 4, r.Top + 4);
                graphics.DrawLine(pen, r.Left + 4, r.Top + 10, r.Right - 4, r.Top + 10);
                graphics.DrawLine(pen, r.Left + 4, r.Top + 16, r.Right - 8, r.Top + 16);
                break;
            case "History":
                graphics.DrawEllipse(pen, r.Left + 2, r.Top + 2, 16, 16);
                graphics.DrawLine(pen, r.Left + 10, r.Top + 10, r.Left + 10, r.Top + 5);
                graphics.DrawLine(pen, r.Left + 10, r.Top + 10, r.Left + 15, r.Top + 12);
                break;
            case "Statistics":
                graphics.FillRectangle(brush, r.Left + 3, r.Bottom - 7, 3, 7);
                graphics.FillRectangle(brush, r.Left + 9, r.Bottom - 13, 3, 13);
                graphics.FillRectangle(brush, r.Left + 15, r.Bottom - 18, 3, 18);
                break;
            case "Settings":
                graphics.DrawEllipse(pen, r.Left + 4, r.Top + 4, 12, 12);
                graphics.DrawLine(pen, r.Left + 10, r.Top, r.Left + 10, r.Top + 4);
                graphics.DrawLine(pen, r.Left + 10, r.Bottom - 4, r.Left + 10, r.Bottom);
                graphics.DrawLine(pen, r.Left, r.Top + 10, r.Left + 4, r.Top + 10);
                graphics.DrawLine(pen, r.Right - 4, r.Top + 10, r.Right, r.Top + 10);
                break;
        }
    }
}

public sealed class MiniChart : Control
{
    public string ChartTitle { get; set; } = string.Empty;
    public bool DarkMode { get; set; } = true;
    public List<(string Label, int Value)> Data { get; set; } = [];
    public Color Accent { get; set; } = ModernTheme.Primary;

    public MiniChart()
    {
        DoubleBuffered = true;
        Dock = DockStyle.Fill;
        MinimumSize = new Size(220, 180);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 80 || Height < 80)
        {
            return;
        }

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(ModernTheme.CardBack(DarkMode));

        var titleHeight = LayoutHelpers.MeasureLabelHeight(ChartTitle, ModernTheme.H2Font, Width - 32, wrap: false);
        var titleRect = new Rectangle(16, 12, Width - 32, titleHeight);
        TextRenderer.DrawText(e.Graphics, ChartTitle, ModernTheme.H2Font, titleRect, ModernTheme.Fore(DarkMode), TextFormatFlags.Left | TextFormatFlags.EndEllipsis);

        var labelBand = 28;
        var plot = new Rectangle(22, titleRect.Bottom + 12, Width - 44, Height - titleRect.Bottom - labelBand - 20);
        if (plot.Height < 40 || plot.Width < 40)
        {
            return;
        }

        using var gridPen = new Pen(Color.FromArgb(45, 148, 163, 184));
        e.Graphics.DrawLine(gridPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);

        if (Data.Count == 0)
        {
            TextRenderer.DrawText(e.Graphics, "No data yet", ModernTheme.BodyFont, plot, ModernTheme.Muted(DarkMode), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            return;
        }

        var gap = Math.Max(4, plot.Width / (Data.Count * 8));
        var barWidth = Math.Max(8, (plot.Width - gap * (Data.Count + 1)) / Data.Count);
        using var fill = new SolidBrush(Accent);
        for (var i = 0; i < Data.Count; i++)
        {
            var x = plot.Left + gap + i * (barWidth + gap);
            var value = Math.Clamp(Data[i].Value, 0, 100);
            var height = Math.Max(4, (int)(plot.Height * value / 100d));
            var bar = new Rectangle(x, plot.Bottom - height, barWidth, height);
            using var path = ModernCard.RoundedRect(bar, 7);
            e.Graphics.FillPath(fill, path);
            var labelRect = new Rectangle(x - 8, plot.Bottom + 6, barWidth + 16, labelBand);
            TextRenderer.DrawText(e.Graphics, Data[i].Label, ModernTheme.SmallFont, labelRect, ModernTheme.Muted(DarkMode), TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}

public sealed class ModernTextBox : TextBox
{
    public ModernTextBox()
    {
        BorderStyle = BorderStyle.None;
        Font = ModernTheme.BodyFont;
        Multiline = true;
        ScrollBars = ScrollBars.Vertical;
        Margin = new Padding(0);
        Dock = DockStyle.Fill;
        Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
    }

    public void Apply(bool darkMode)
    {
        BackColor = ModernTheme.CardBack(darkMode);
        ForeColor = ModernTheme.Fore(darkMode);
    }
}

public sealed class SettingsCard : ModernCard
{
    private readonly TableLayoutPanel _layout = new();
    public Label TitleLabel { get; }
    public Label DescriptionLabel { get; }
    public Panel ActionHost { get; } = new();

    public SettingsCard()
    {
        Margin = new Padding(0);
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        _layout.Dock = DockStyle.Top;
        _layout.AutoSize = true;
        _layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _layout.ColumnCount = 2;
        _layout.RowCount = 2;
        _layout.BackColor = Color.Transparent;
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        TitleLabel = LayoutHelpers.SafeLabel(string.Empty, ModernTheme.H2Font, ModernTheme.Text);
        DescriptionLabel = LayoutHelpers.SafeLabel(string.Empty, ModernTheme.SmallFont, ModernTheme.SecondaryText, wrap: true);
        ActionHost.AutoSize = true;
        ActionHost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        ActionHost.BackColor = Color.Transparent;
        ActionHost.Margin = new Padding(8, 0, 0, 0);
        ActionHost.Dock = DockStyle.Fill;

        _layout.Controls.Add(TitleLabel, 0, 0);
        _layout.Controls.Add(ActionHost, 1, 0);
        _layout.SetRowSpan(ActionHost, 2);
        _layout.Controls.Add(DescriptionLabel, 0, 1);
        Controls.Add(_layout);
    }

    public void Bind(string title, string description, bool darkMode)
    {
        BackColor = ModernTheme.CardBack(darkMode);
        TitleLabel.Text = title;
        TitleLabel.ForeColor = ModernTheme.Fore(darkMode);
        DescriptionLabel.Text = description;
        DescriptionLabel.ForeColor = ModernTheme.Muted(darkMode);
        PerformLayout();
    }

    public void SetAction(Control action)
    {
        ActionHost.Controls.Clear();
        action.Anchor = AnchorStyles.None;
        action.Margin = new Padding(0);
        ActionHost.Controls.Add(action);
    }
}
