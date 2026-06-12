namespace MorningSavers.Utilities;

public sealed class ResponsiveStatGrid : Panel
{
    private readonly TableLayoutPanel _grid = new();
    private readonly List<Control> _cards = [];

    public ResponsiveStatGrid()
    {
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        BackColor = Color.Transparent;
        Margin = new Padding(0);

        _grid.Dock = DockStyle.Top;
        _grid.AutoSize = true;
        _grid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _grid.BackColor = Color.Transparent;
        _grid.Margin = new Padding(0);
        _grid.Padding = new Padding(0);
        Controls.Add(_grid);

        Resize += (_, _) => Relayout();
    }

    public void SetCards(IEnumerable<Control> cards)
    {
        _cards.Clear();
        _cards.AddRange(cards);
        Relayout();
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        var width = proposedSize.Width > 0 ? proposedSize.Width : Parent?.ClientSize.Width ?? 1100;
        LayoutHelpers.LayoutStatGrid(_grid, _cards, width);
        var height = _grid.GetPreferredSize(proposedSize).Height + Padding.Vertical + Margin.Vertical;
        return new Size(width, Math.Max(120, height));
    }

    private void Relayout()
    {
        var width = Parent?.ClientSize.Width > 0 ? Parent.ClientSize.Width : ClientSize.Width;
        if (width <= 0)
        {
            width = 1100;
        }

        LayoutHelpers.LayoutStatGrid(_grid, _cards, width);
        _grid.PerformLayout();
        PerformLayout();
    }
}
