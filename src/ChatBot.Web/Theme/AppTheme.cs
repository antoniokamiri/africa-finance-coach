using MudBlazor;

namespace ChatBot.Web.Theme;

/// <summary>
/// The single place where the app's colours and fonts are defined.
/// The account pages (static, no MudBlazor) mirror these colours in wwwroot/app.css.
/// </summary>
public static class AppTheme
{
    public const string PrimaryColor = "#0F766E";   // teal: growth, calm
    public const string SecondaryColor = "#B45309"; // amber: highlights

    // System fonts: no call to an external font service, so no tracking and a simpler CSP.
    private static readonly string[] FontStack =
        ["system-ui", "-apple-system", "Segoe UI", "Roboto", "Helvetica Neue", "Arial", "sans-serif"];

    public static MudTheme Create() => new()
    {
        PaletteLight = new PaletteLight
        {
            Primary = PrimaryColor,
            Secondary = SecondaryColor,
            AppbarBackground = PrimaryColor,
        },
        Typography = new Typography
        {
            Default = new DefaultTypography { FontFamily = FontStack },
        },
    };
}
