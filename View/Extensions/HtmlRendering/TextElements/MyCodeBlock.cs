using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;

namespace View.Extensions.HtmlRendering.TextElements;

internal sealed class MyCodeBlock {
    public TextElement TextElement { get; }

    public MyCodeBlock(string text, HtmlThemes themes) {
        var paragraph = new Paragraph();
        var lines = text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        for (var i = 0; i < lines.Length; i++) {
            if (i > 0) {
                paragraph.Inlines.Add(new LineBreak());
            }
            paragraph.Inlines.Add(new Run { Text = lines[i] });
        }

        var richTextBlock = new Microsoft.UI.Xaml.Controls.RichTextBlock {
            FontFamily = themes.CodeBlockFontFamily,
            Foreground = themes.CodeBlockForeground,
        };
        richTextBlock.Blocks.Add(paragraph);

        var border = new Border {
            Background = themes.CodeBlockBackground,
            BorderBrush = themes.CodeBlockBorderBrush,
            BorderThickness = themes.CodeBlockBorderThickness,
            Padding = themes.CodeBlockPadding,
            Margin = themes.CodeBlockMargin,
            CornerRadius = themes.CodeBlockCornerRadius,
            Child = richTextBlock,
        };

        var containerParagraph = new Paragraph();
        containerParagraph.Inlines.Add(new InlineUIContainer { Child = border });
        TextElement = containerParagraph;
    }
}
