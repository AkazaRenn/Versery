using Microsoft.UI.Xaml.Documents;

namespace View.Extensions.HtmlRendering.TextElements;

internal sealed class MyLineBreak
{
    public TextElement TextElement { get; }

    public MyLineBreak()
    {
        TextElement = new LineBreak();
    }
}
