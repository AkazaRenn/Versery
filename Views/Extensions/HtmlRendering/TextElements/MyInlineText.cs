using Microsoft.UI.Xaml.Documents;

namespace Views.Extensions.HtmlRendering.TextElements;

internal sealed class MyInlineText {
    public TextElement TextElement { get; }

    public MyInlineText(string text) {
        TextElement = new Run { Text = text };
    }
}
