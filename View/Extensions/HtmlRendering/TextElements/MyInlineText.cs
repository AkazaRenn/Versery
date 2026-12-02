using Microsoft.UI.Xaml.Documents;

namespace View.Extensions.HtmlRendering.TextElements;

internal sealed class MyInlineText
{
    public TextElement TextElement { get; }

    public MyInlineText(string text)
    {
        TextElement = new Run { Text = text };
    }
}
