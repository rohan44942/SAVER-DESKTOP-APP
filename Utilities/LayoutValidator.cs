namespace MorningSavers.Utilities;

public sealed class LayoutViolation
{
    public required Control Control { get; init; }
    public required Control Parent { get; init; }
    public required string Message { get; init; }
    public Rectangle ControlBounds { get; init; }
    public Rectangle ParentClientBounds { get; init; }
}

public static class LayoutValidator
{
    public static IReadOnlyList<LayoutViolation> Validate(Control root, bool includeInvisible = false)
    {
        var violations = new List<LayoutViolation>();
        ValidateRecursive(root, violations, includeInvisible);
        return violations;
    }

    public static void AssertValid(Control root, string context)
    {
        var violations = Validate(root);
        if (violations.Count == 0)
        {
            return;
        }

        var details = string.Join(
            Environment.NewLine,
            violations.Take(12).Select(v =>
                $"{v.Message} | control={v.Control.Name}:{v.Control.GetType().Name} bounds={v.ControlBounds} parent={v.Parent.Name}:{v.Parent.GetType().Name} client={v.ParentClientBounds}"));

        throw new InvalidOperationException($"Layout validation failed ({context}):{Environment.NewLine}{details}");
    }

    private static void ValidateRecursive(Control control, List<LayoutViolation> violations, bool includeInvisible)
    {
        if (!includeInvisible && (!control.Visible || control.Width <= 0 || control.Height <= 0))
        {
            return;
        }

        if (control.Parent is not null)
        {
            CheckBounds(control, control.Parent, violations);
            CheckOverlaps(control, control.Parent, violations);
        }

        foreach (Control child in control.Controls)
        {
            ValidateRecursive(child, violations, includeInvisible);
        }
    }

    private static void CheckBounds(Control control, Control parent, List<LayoutViolation> violations)
    {
        if (parent is FlowLayoutPanel or TableLayoutPanel)
        {
            return;
        }

        if (parent is ScrollableControl scrollableParent && scrollableParent.AutoScroll)
        {
            return;
        }

        if (parent.AutoSize || parent is ResponsiveStatGrid)
        {
            return;
        }

        if (IsInsideAutoScrollAncestor(control))
        {
            return;
        }

        var parentClient = new Rectangle(Point.Empty, parent.ClientSize);
        var bounds = control.Bounds;

        if (bounds.Right > parentClient.Right + 1)
        {
            violations.Add(new LayoutViolation
            {
                Control = control,
                Parent = parent,
                Message = "Control exceeds parent right edge",
                ControlBounds = bounds,
                ParentClientBounds = parentClient
            });
        }

        if (bounds.Bottom > parentClient.Bottom + 1)
        {
            violations.Add(new LayoutViolation
            {
                Control = control,
                Parent = parent,
                Message = "Control exceeds parent bottom edge",
                ControlBounds = bounds,
                ParentClientBounds = parentClient
            });
        }

        if (bounds.Left < -1 || bounds.Top < -1)
        {
            violations.Add(new LayoutViolation
            {
                Control = control,
                Parent = parent,
                Message = "Control renders outside parent origin",
                ControlBounds = bounds,
                ParentClientBounds = parentClient
            });
        }
    }

    private static void CheckOverlaps(Control control, Control parent, List<LayoutViolation> violations)
    {
        if (parent is TableLayoutPanel or FlowLayoutPanel or SplitContainer)
        {
            return;
        }

        if (parent.Controls.Count < 2)
        {
            return;
        }

        var siblings = parent.Controls.Cast<Control>()
            .Where(c => c.Visible && c != control && c.Bounds.IntersectsWith(control.Bounds))
            .ToList();

        foreach (var sibling in siblings)
        {
            if (IsDockSiblingPair(control, sibling))
            {
                continue;
            }

            var intersection = Rectangle.Intersect(control.Bounds, sibling.Bounds);
            if (intersection.Width <= 1 || intersection.Height <= 1)
            {
                continue;
            }

            violations.Add(new LayoutViolation
            {
                Control = control,
                Parent = parent,
                Message = $"Control overlaps sibling '{sibling.Name}:{sibling.GetType().Name}'",
                ControlBounds = control.Bounds,
                ParentClientBounds = new Rectangle(Point.Empty, parent.ClientSize)
            });
        }
    }

    private static bool IsInsideAutoScrollAncestor(Control control)
    {
        for (var parent = control.Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is ScrollableControl scrollable && scrollable.AutoScroll)
            {
                return true;
            }

            if (parent.AutoSize)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsDockSiblingPair(Control a, Control b)
    {
        if (a.Dock != DockStyle.None && b.Dock != DockStyle.None)
        {
            return true;
        }

        return a.Dock == DockStyle.Fill || b.Dock == DockStyle.Fill;
    }
}
