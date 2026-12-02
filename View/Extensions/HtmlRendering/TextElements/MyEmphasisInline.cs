using Microsoft.UI.Xaml.Documents;
using Windows.UI.Text;
using FontWeight = Windows.UI.Text.FontWeight;
using FontWeights = Microsoft.UI.Text.FontWeights;

namespace View.Extensions.HtmlRendering.TextElements;

internal sealed class MyEmphasisInline
{
    private readonly Span _span = new();

    public TextElement TextElement => _span;

    public MyEmphasisInline() { }

    public void SetBold(FontWeight? fontWeight = null)
    {
        _span.FontWeight = fontWeight ?? FontWeights.Bold;
    }

    public void SetItalic()
    {
        _span.FontStyle = FontStyle.Italic;
    }

    public void SetStrikeThrough()
    {
        _span.TextDecorations = Windows.UI.Text.TextDecorations.Strikethrough;
    }

    public void SetUnderline() => _span.TextDecorations = Windows.UI.Text.TextDecorations.Underline;

}
