using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Documents;

namespace View.Extensions.HtmlRendering.TextElements;

internal sealed class MyParagraph
{
    private readonly Paragraph _paragraph = new();

    public TextElement TextElement => _paragraph;

    public MyParagraph(HtmlThemes themes, int listDepth = 0, string? marker = null)
    {
        _paragraph.Margin = new Thickness(
            themes.ListGutterWidth * listDepth,
            0,
            0,
            0);
        if (themes.ParagraphLineHeight > 0) {
            _paragraph.LineHeight = themes.ParagraphLineHeight;
        }

        if (marker is not null) {
            _paragraph.Inlines.Add(new Run {
                Text = marker + new string(' ', (int)themes.ListBulletSpacing),
            });
            _paragraph.TextIndent = -themes.ListGutterWidth;
        }
    }

}
