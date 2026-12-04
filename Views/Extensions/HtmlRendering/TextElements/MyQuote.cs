using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;

namespace Views.Extensions.HtmlRendering.TextElements;

internal sealed class MyQuote {
    public TextElement TextElement { get; }

    public MyQuote(Paragraph content, HtmlThemes themes) {
        var grid = new Grid {
            Margin = themes.QuoteMargin,
        };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

        var bar = new Grid {
            Width = themes.QuoteBorderThickness.Left > 0 ? themes.QuoteBorderThickness.Left : 4,
            Background = themes.QuoteBorderBrush,
            VerticalAlignment = VerticalAlignment.Stretch,
            Margin = new Thickness(0, 0, 4, 0),
        };
        bar.SetValue(Grid.ColumnProperty, 0);
        grid.Children.Add(bar);

        var richTextBlock = new Microsoft.UI.Xaml.Controls.RichTextBlock {
            Foreground = themes.QuoteForeground,
        };
        richTextBlock.Blocks.Add(content);
        var rightGrid = new Grid {
            Padding = themes.QuotePadding,
            Background = themes.QuoteBackground,
            CornerRadius = themes.QuoteCornerRadius,
        };
        rightGrid.Children.Add(richTextBlock);
        rightGrid.SetValue(Grid.ColumnProperty, 1);
        grid.Children.Add(rightGrid);

        var paragraph = new Paragraph();
        paragraph.Inlines.Add(new InlineUIContainer { Child = grid });
        TextElement = paragraph;
    }
}
