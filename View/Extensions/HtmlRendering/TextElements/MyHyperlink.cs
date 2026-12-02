using Microsoft.UI.Xaml.Documents;

namespace View.Extensions.HtmlRendering.TextElements;

internal sealed class MyHyperlink
{
    private readonly Hyperlink _hyperlink;

    public TextElement TextElement => _hyperlink;

    public MyHyperlink(Uri uri, HtmlThemes themes)
    {
        _hyperlink = new Hyperlink {
            NavigateUri = uri,
            Foreground = themes.LinkForeground,
        };
    }
}
