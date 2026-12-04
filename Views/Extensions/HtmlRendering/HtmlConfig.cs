namespace Views.Extensions.HtmlRendering;

public sealed record HtmlConfig {
    public HtmlThemes Themes { get; init; } = HtmlThemes.Default;

    public static HtmlConfig Default { get; } = new();
}
