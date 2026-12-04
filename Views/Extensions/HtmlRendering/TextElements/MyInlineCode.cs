using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Media.Media3D;

namespace Views.Extensions.HtmlRendering.TextElements;

internal sealed class MyInlineCode {
    public Inline TextElement { get; }

    public MyInlineCode(string text, HtmlThemes themes) {
        var border = new Border {
            VerticalAlignment = VerticalAlignment.Bottom,
            Background = themes.InlineCodeBackground,
            BorderBrush = themes.InlineCodeBorderBrush,
            BorderThickness = themes.InlineCodeBorderThickness,
            CornerRadius = themes.InlineCodeCornerRadius,
            Padding = themes.InlineCodePadding,
            Child = new TextBlock {
                Text = text,
                Foreground = themes.InlineCodeForeground,
                FontSize = themes.InlineCodeFontSize,
                FontWeight = themes.InlineCodeFontWeight,
                TextWrapping = TextWrapping.NoWrap,
            },
            Transform3D = new CompositeTransform3D { TranslateY = 4 },
        };
        TextElement = new InlineUIContainer { Child = border };
    }
}
