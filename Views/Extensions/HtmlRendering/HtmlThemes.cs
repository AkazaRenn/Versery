using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using FontWeight = Windows.UI.Text.FontWeight;
using FontWeights = Microsoft.UI.Text.FontWeights;

namespace Views.Extensions.HtmlRendering;

public sealed class HtmlThemes {
    public static HtmlThemes Default { get; } = new();

    public Brush InlineCodeBackground { get; set; } = ThemeBrush("CardBackgroundFillColorSecondaryBrush");
    public Brush InlineCodeForeground { get; set; } = ThemeBrush("TextFillColorPrimaryBrush");
    public Brush InlineCodeBorderBrush { get; set; } = ThemeBrush("CardStrokeColorDefaultBrush");
    public Thickness InlineCodeBorderThickness { get; set; } = new(1);
    public CornerRadius InlineCodeCornerRadius { get; set; } = new(2);
    public Thickness InlineCodePadding { get; set; } = new(0);
    public double InlineCodeFontSize { get; set; } = 10;
    public FontWeight InlineCodeFontWeight { get; set; } = FontWeights.Normal;
    public FontWeight BoldFontWeight { get; set; } = FontWeights.SemiBold;

    public Brush CodeBlockBackground { get; set; } = ThemeBrush("CardBackgroundFillColorSecondaryBrush");
    public Brush CodeBlockBorderBrush { get; set; } = ThemeBrush("CardStrokeColorDefaultBrush");
    public Thickness CodeBlockBorderThickness { get; set; } = new(1);
    public Thickness CodeBlockPadding { get; set; } = new(8);
    public Thickness CodeBlockMargin { get; set; } = new(0, 8, 0, 8);
    public FontFamily CodeBlockFontFamily { get; set; } = new("Consolas");
    public Brush CodeBlockForeground { get; set; } = ThemeBrush("TextFillColorPrimaryBrush");
    public CornerRadius CodeBlockCornerRadius { get; set; } = new(4);

    public Brush LinkForeground { get; set; } = ThemeBrush("AccentTextFillColorPrimaryBrush");

    public double ParagraphLineHeight { get; set; }
    public double ListBulletSpacing { get; set; } = 4;
    public double ListGutterWidth { get; set; } = 32;

    public Brush QuoteBackground { get; set; } = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
    public Brush QuoteBorderBrush { get; set; } = ThemeBrush("CardStrokeColorDefaultBrush");
    public Thickness QuoteBorderThickness { get; set; } = new(4, 0, 0, 0);
    public Brush QuoteForeground { get; set; } = ThemeBrush("TextFillColorPrimaryBrush");
    public Thickness QuoteMargin { get; set; } = new(0, 4, 0, 4);
    public Thickness QuotePadding { get; set; } = new(4);
    public CornerRadius QuoteCornerRadius { get; set; } = new(4);

    private static Brush ThemeBrush(string key) => (Brush)Application.Current.Resources[key];
}
