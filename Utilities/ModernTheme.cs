namespace MorningSavers.Utilities;

public static class ModernTheme
{
    public static readonly Color Background = ColorTranslator.FromHtml("#0F172A");
    public static readonly Color Surface = ColorTranslator.FromHtml("#111827");
    public static readonly Color Card = ColorTranslator.FromHtml("#1F2937");
    public static readonly Color CardHover = ColorTranslator.FromHtml("#263449");
    public static readonly Color Primary = ColorTranslator.FromHtml("#3B82F6");
    public static readonly Color Success = ColorTranslator.FromHtml("#22C55E");
    public static readonly Color Warning = ColorTranslator.FromHtml("#F59E0B");
    public static readonly Color Text = ColorTranslator.FromHtml("#F9FAFB");
    public static readonly Color SecondaryText = ColorTranslator.FromHtml("#94A3B8");
    public static readonly Color Border = Color.FromArgb(50, 71, 85, 105);
    public static readonly Color LightBackground = ColorTranslator.FromHtml("#F8FAFC");
    public static readonly Color LightSurface = ColorTranslator.FromHtml("#FFFFFF");
    public static readonly Color LightCard = ColorTranslator.FromHtml("#FFFFFF");
    public static readonly Color LightText = ColorTranslator.FromHtml("#0F172A");
    public static readonly Color LightSecondaryText = ColorTranslator.FromHtml("#64748B");
    public static readonly Font TitleFont = CreateFont("Segoe UI Variable Display", 24F, FontStyle.Bold);
    public static readonly Font H2Font = CreateFont("Segoe UI Variable Display", 16F, FontStyle.Bold);
    public static readonly Font BodyFont = CreateFont("Segoe UI Variable Text", 10.5F, FontStyle.Regular);
    public static readonly Font SmallFont = CreateFont("Segoe UI Variable Text", 9F, FontStyle.Regular);

    public static Color PageBack(bool dark) => dark ? Background : LightBackground;
    public static Color SurfaceBack(bool dark) => dark ? Surface : LightSurface;
    public static Color CardBack(bool dark) => dark ? Card : LightCard;
    public static Color Fore(bool dark) => dark ? Text : LightText;
    public static Color Muted(bool dark) => dark ? SecondaryText : LightSecondaryText;

    private static Font CreateFont(string family, float size, FontStyle style)
    {
        try
        {
            return new Font(family, size, style, GraphicsUnit.Point);
        }
        catch
        {
            return new Font("Segoe UI", size, style, GraphicsUnit.Point);
        }
    }
}
