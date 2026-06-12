namespace MorningSavers.Utilities;

public sealed record Theme(
    Color Back,
    Color Panel,
    Color Text,
    Color Muted,
    Color Accent,
    Color AccentText,
    Color Border,
    Color Success)
{
    public static Theme Light { get; } = new(
        Color.FromArgb(246, 248, 251),
        Color.White,
        Color.FromArgb(28, 35, 45),
        Color.FromArgb(91, 103, 118),
        Color.FromArgb(32, 132, 117),
        Color.White,
        Color.FromArgb(222, 229, 237),
        Color.FromArgb(36, 150, 96));

    public static Theme Dark { get; } = new(
        Color.FromArgb(23, 26, 31),
        Color.FromArgb(34, 39, 46),
        Color.FromArgb(238, 242, 247),
        Color.FromArgb(169, 179, 192),
        Color.FromArgb(71, 176, 155),
        Color.FromArgb(14, 24, 28),
        Color.FromArgb(58, 66, 78),
        Color.FromArgb(74, 203, 133));
}
