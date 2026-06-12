namespace MorningSavers.Utilities;

public static class ThemeManager
{
    public static void Apply(Control root, Theme theme)
    {
        root.BackColor = theme.Back;
        root.ForeColor = theme.Text;
        ApplyRecursive(root, theme);
    }

    private static void ApplyRecursive(Control control, Theme theme)
    {
        foreach (Control child in control.Controls)
        {
            switch (child)
            {
                case Panel or TabPage or GroupBox:
                    child.BackColor = theme.Panel;
                    child.ForeColor = theme.Text;
                    break;
                case Label label when label.Tag?.ToString() == "muted":
                    label.BackColor = Color.Transparent;
                    label.ForeColor = theme.Muted;
                    break;
                case Label label:
                    label.BackColor = Color.Transparent;
                    label.ForeColor = theme.Text;
                    break;
                case TextBox textBox:
                    textBox.BackColor = theme.Panel;
                    textBox.ForeColor = theme.Text;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                    break;
                case DataGridView grid:
                    ApplyGrid(grid, theme);
                    break;
                case CheckBox checkBox:
                    checkBox.BackColor = Color.Transparent;
                    checkBox.ForeColor = theme.Text;
                    break;
                case ProgressBar:
                    break;
                case Button button:
                    button.BackColor = theme.Accent;
                    button.ForeColor = theme.AccentText;
                    break;
                default:
                    child.BackColor = theme.Back;
                    child.ForeColor = theme.Text;
                    break;
            }

            ApplyRecursive(child, theme);
        }
    }

    private static void ApplyGrid(DataGridView grid, Theme theme)
    {
        grid.BackgroundColor = theme.Panel;
        grid.GridColor = theme.Border;
        grid.ForeColor = theme.Text;
        grid.DefaultCellStyle.BackColor = theme.Panel;
        grid.DefaultCellStyle.ForeColor = theme.Text;
        grid.DefaultCellStyle.SelectionBackColor = theme.Accent;
        grid.DefaultCellStyle.SelectionForeColor = theme.AccentText;
        grid.ColumnHeadersDefaultCellStyle.BackColor = theme.Back;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = theme.Text;
        grid.EnableHeadersVisualStyles = false;
    }
}
