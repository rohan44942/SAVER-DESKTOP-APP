namespace MorningSavers.Utilities;

public static class LayoutHelpers
{
    public const int CardRadius = 16;
    public const int CardPadding = 20;
    public const int CardMargin = 12;
    public const int SidebarExpandedWidth = 220;
    public const int SidebarCollapsedWidth = 72;

    public static Label SafeLabel(
        string text,
        Font font,
        Color foreColor,
        DockStyle dock = DockStyle.None,
        bool wrap = false)
    {
        var label = new Label
        {
            Text = text,
            Font = font,
            ForeColor = foreColor,
            BackColor = Color.Transparent,
            AutoEllipsis = true,
            AutoSize = true,
            Dock = dock,
            Margin = new Padding(0, 0, 0, wrap ? 4 : 2),
            UseCompatibleTextRendering = true
        };

        if (wrap)
        {
            label.MaximumSize = new Size(10_000, 0);
        }

        return label;
    }

    public static void ConstrainLabelWidth(Label label, int maxWidth)
    {
        label.MaximumSize = new Size(Math.Max(40, maxWidth), 0);
        label.AutoSize = true;
    }

    public static int MeasureLabelHeight(string text, Font font, int maxWidth, bool wrap)
    {
        if (string.IsNullOrEmpty(text))
        {
            return font.Height + 4;
        }

        var flags = TextFormatFlags.Left | TextFormatFlags.NoPadding;
        flags |= wrap ? TextFormatFlags.WordBreak : TextFormatFlags.SingleLine;
        flags |= TextFormatFlags.EndEllipsis;

        var size = TextRenderer.MeasureText(text, font, new Size(Math.Max(40, maxWidth), int.MaxValue), flags);
        return Math.Max(font.Height + 4, size.Height + 2);
    }

    public static Panel CreatePageShell(string title, string subtitle, bool darkMode, out Panel body)
    {
        var page = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = ModernTheme.PageBack(darkMode),
            Padding = new Padding(0)
        };

        var header = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, CardMargin)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var titleLabel = SafeLabel(title, ModernTheme.TitleFont, ModernTheme.Fore(darkMode), DockStyle.Fill);
        titleLabel.Margin = new Padding(0, 0, 0, 4);
        var subtitleLabel = SafeLabel(subtitle, ModernTheme.BodyFont, ModernTheme.Muted(darkMode), DockStyle.Fill, wrap: true);
        header.Controls.Add(titleLabel, 0, 0);
        header.Controls.Add(subtitleLabel, 0, 1);

        body = new Panel
        {
            Name = "Body",
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = Color.Transparent,
            Padding = new Padding(0)
        };

        page.Controls.Add(body);
        page.Controls.Add(header);
        return page;
    }

    public static ModernCard CreateCard(bool darkMode, DockStyle dock = DockStyle.Fill)
    {
        return new ModernCard
        {
            BackColor = ModernTheme.CardBack(darkMode),
            BorderColor = ModernTheme.Border,
            Dock = dock,
            Margin = new Padding(CardMargin / 2),
            Padding = new Padding(CardPadding)
        };
    }

    public static Panel CreateScrollPanel(Color? backColor = null)
    {
        return new Panel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = backColor ?? Color.Transparent
        };
    }

    public static TableLayoutPanel CreateVerticalList(Panel scrollHost)
    {
        var list = new TableLayoutPanel
        {
            ColumnCount = 1,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Dock = DockStyle.Top,
            BackColor = Color.Transparent,
            Padding = new Padding(0),
            Margin = new Padding(0)
        };
        list.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        void syncWidth()
        {
            list.Width = Math.Max(
                240,
                scrollHost.ClientSize.Width - scrollHost.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 6);
        }

        scrollHost.Resize += (_, _) => syncWidth();
        scrollHost.HandleCreated += (_, _) => syncWidth();
        scrollHost.Controls.Add(list);
        list.Layout += (_, _) => syncWidth();
        syncWidth();
        return list;
    }

    public static void AddVerticalListItem(TableLayoutPanel list, Control item)
    {
        var row = list.RowCount;
        list.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        item.Dock = DockStyle.Fill;
        item.Margin = new Padding(0, 0, 0, CardMargin);
        item.MinimumSize = new Size(200, item.MinimumSize.Height);
        list.Controls.Add(item, 0, row);
        list.RowCount = row + 1;
    }

    public static int StatColumnsForWidth(int width) => width switch
    {
        >= 1100 => 4,
        >= 600 => 2,
        _ => 1
    };

    public static void LayoutStatGrid(TableLayoutPanel grid, IReadOnlyList<Control> cards, int availableWidth)
    {
        var columns = StatColumnsForWidth(availableWidth);
        var rows = (int)Math.Ceiling(cards.Count / (double)columns);

        grid.SuspendLayout();
        grid.Controls.Clear();
        grid.ColumnStyles.Clear();
        grid.RowStyles.Clear();
        grid.ColumnCount = columns;
        grid.RowCount = rows;

        for (var c = 0; c < columns; c++)
        {
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
        }

        for (var r = 0; r < rows; r++)
        {
            grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }

        for (var i = 0; i < cards.Count; i++)
        {
            var col = i % columns;
            var row = i / columns;
            var card = cards[i];
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(CardMargin / 2);
            grid.Controls.Add(card, col, row);
        }

        grid.ResumeLayout(true);
    }

    public static TableLayoutPanel CenterControl(Control control, int minSize, int maxSize)
    {
        var host = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 3,
            BackColor = Color.Transparent,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };

        for (var i = 0; i < 3; i++)
        {
            host.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            host.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33f));
        }

        control.Anchor = AnchorStyles.None;
        control.MinimumSize = new Size(minSize, minSize);
        control.MaximumSize = new Size(maxSize, maxSize);
        control.Margin = new Padding(0);

        void resize()
        {
            var bounds = host.ClientRectangle;
            var size = Math.Clamp(Math.Min(bounds.Width, bounds.Height) - 16, minSize, maxSize);
            control.Size = new Size(size, size);
        }

        host.Resize += (_, _) => resize();
        host.Controls.Add(control, 1, 1);
        host.Layout += (_, _) => resize();
        host.HandleCreated += (_, _) => resize();
        return host;
    }
}
