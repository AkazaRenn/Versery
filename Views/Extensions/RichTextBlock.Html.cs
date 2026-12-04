using DependencyPropertyGenerator;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using ViewModels.Extensions;
using Views.Controls.Components;
using Views.Extensions.HtmlRendering;
using Views.Extensions.HtmlRendering.TextElements;

namespace Views.Extensions;

[AttachedDependencyProperty<Html, DependencyObject>("Html")]
public static partial class RichTextBlock {
    static async partial void OnHtmlChanged(DependencyObject dependencyObject, Html? oldValue, Html? newValue) {
        if ((oldValue == newValue) ||
            (newValue is not Html newVm)) {
            return;
        }

        if (dependencyObject is Microsoft.UI.Xaml.Controls.RichTextBlock richTextBlock) {
            RenderRichContent(richTextBlock, newVm);
        }
    }

    private static void RenderRichContent(Microsoft.UI.Xaml.Controls.RichTextBlock richTextBlock, Html html) {
        var blocks = richTextBlock.Blocks;
        var config = HtmlConfig.Default;
        blocks.Clear();
        richTextBlock.MaxHeight = double.PositiveInfinity;

        foreach (var paragraphToken in html.ContentToken.Paragraphs) {
            Paragraph renderedParagraph;
            if (paragraphToken.IsCodeBlock) {
                renderedParagraph = (Paragraph)new MyCodeBlock(
                    GetCodeText(paragraphToken.Inlines),
                    config.Themes).TextElement;
                if (paragraphToken.Marker is not null) {
                    renderedParagraph.Inlines.Insert(0, new Run {
                        Text = paragraphToken.Marker
                            + new string(' ', (int)config.Themes.ListBulletSpacing),
                    });
                    renderedParagraph.TextIndent = -config.Themes.ListGutterWidth;
                }
                renderedParagraph.Margin = new Thickness(
                    config.Themes.ListGutterWidth * paragraphToken.ListDepth,
                    renderedParagraph.Margin.Top,
                    renderedParagraph.Margin.Right,
                    renderedParagraph.Margin.Bottom);
            } else {
                var paragraph = (Paragraph)new MyParagraph(
                    config.Themes,
                    paragraphToken.ListDepth,
                    paragraphToken.Marker).TextElement;
                foreach (var inline in RenderParagraph(paragraphToken, html.Emojis, richTextBlock.FontSize, config)) {
                    paragraph.Inlines.Add(inline);
                }
                renderedParagraph = paragraph;
            }

            for (var depth = 0; depth < paragraphToken.QuoteDepth; depth++) {
                renderedParagraph = (Paragraph)new MyQuote(renderedParagraph, config.Themes).TextElement;
            }
            blocks.Add(renderedParagraph);
        }

        for (var i = 0; i < blocks.Count; i++) {
            var block = blocks[i];
            block.Margin = new Thickness(
                block.Margin.Left,
                block.Margin.Top,
                block.Margin.Right,
                i == blocks.Count - 1 ? 0 : richTextBlock.FontSize);
        }
    }

    private static IEnumerable<Inline> RenderParagraph(
        ParagraphToken paragraphToken,
        IReadOnlyDictionary<string, Task<Uri?>> emojis,
        double fontSize,
        HtmlConfig config) {
        foreach (var inlineToken in paragraphToken.Inlines) {
            var inline = RenderInline(inlineToken, emojis, fontSize, config);
            if (inline != null) {
                yield return inline;
            }
        }
    }

    private static Inline? RenderInline(
        InlineToken token,
        IReadOnlyDictionary<string, Task<Uri?>> emojis,
        double fontSize,
        HtmlConfig config) {
        return token switch {
            TextToken text => (Inline)new MyInlineText(text.Text).TextElement,
            EmojiToken emoji => CreateEmoji(emoji.Shortcode, emojis, fontSize),
            LineBreakToken => (Inline)new MyLineBreak().TextElement,
            BoldToken bold => RenderEmphasis(
                bold.Children,
                emphasis => emphasis.SetBold(config.Themes.BoldFontWeight),
                emojis,
                fontSize,
                config),
            ItalicToken italic => RenderEmphasis(italic.Children, emphasis => emphasis.SetItalic(), emojis, fontSize, config),
            UnderlineToken underline => RenderEmphasis(underline.Children, emphasis => emphasis.SetUnderline(), emojis, fontSize, config),
            StrikethroughToken strikethrough => RenderEmphasis(
                strikethrough.Children,
                emphasis => emphasis.SetStrikeThrough(),
                emojis,
                fontSize,
                config),
            CodeToken code => new MyInlineCode(GetCodeText(code.Children), config.Themes).TextElement,
            RubyToken ruby => RenderRuby(ruby.Children, emojis, fontSize, config),
            RubyTextToken rubyText => RenderInlineChildren(new Span(), rubyText.Children, emojis, fontSize, config),
            RubyFallbackToken => null,
            HyperlinkToken hyperlink when Uri.TryCreate(hyperlink.Href, UriKind.RelativeOrAbsolute, out var uri) =>
                RenderInlineChildren(
                    (Span)new MyHyperlink(uri, config.Themes).TextElement,
                    hyperlink.Children,
                    emojis,
                    fontSize,
                    config),
            HyperlinkToken hyperlink => RenderInlineChildren(new Span(), hyperlink.Children, emojis, fontSize, config),
            _ => null,
        };
    }

    private static string GetCodeText(IEnumerable<InlineToken> tokens) {
        return string.Concat(tokens.Select(token => token switch {
            TextToken text => text.Text,
            EmojiToken emoji => $":{emoji.Shortcode}:",
            LineBreakToken => Environment.NewLine,
            BoldToken bold => GetCodeText(bold.Children),
            ItalicToken italic => GetCodeText(italic.Children),
            UnderlineToken underline => GetCodeText(underline.Children),
            StrikethroughToken strikethrough => GetCodeText(strikethrough.Children),
            CodeToken code => GetCodeText(code.Children),
            RubyToken ruby => GetCodeText(ruby.Children),
            RubyTextToken rubyText => GetCodeText(rubyText.Children),
            HyperlinkToken hyperlink => GetCodeText(hyperlink.Children),
            _ => string.Empty,
        }));
    }

    private static Span RenderEmphasis(
        IReadOnlyCollection<InlineToken> tokens,
        Action<MyEmphasisInline> configure,
        IReadOnlyDictionary<string, Task<Uri?>> emojis,
        double fontSize,
        HtmlConfig config) {
        var emphasis = new MyEmphasisInline();
        configure(emphasis);
        return RenderInlineChildren((Span)emphasis.TextElement, tokens, emojis, fontSize, config);
    }

    private static Span RenderInlineChildren(
        Span span,
        IReadOnlyCollection<InlineToken> tokens,
        IReadOnlyDictionary<string, Task<Uri?>> emojis,
        double fontSize,
        HtmlConfig config) {
        foreach (var token in tokens) {
            var inline = RenderInline(token, emojis, fontSize, config);
            if (inline != null) {
                span.Inlines.Add(inline);
            }
        }

        return span;
    }

    private static Inline RenderRuby(
        IReadOnlyCollection<InlineToken> tokens,
        IReadOnlyDictionary<string, Task<Uri?>> emojis,
        double fontSize,
        HtmlConfig config) {
        var baseTokens = tokens
            .Where(token => token is not RubyTextToken and not RubyFallbackToken)
            .ToArray();
        var annotationTokens = tokens
            .OfType<RubyTextToken>()
            .SelectMany(token => token.Children)
            .ToArray();

        if (annotationTokens.Length == 0) {
            return RenderInlineChildren(new Span(), baseTokens, emojis, fontSize, config);
        }

        var annotation = CreateNestedRichTextBlock(
            annotationTokens,
            emojis,
            fontSize * 0.65,
            config);
        var baseText = CreateNestedRichTextBlock(baseTokens, emojis, fontSize, config);
        annotation.HorizontalAlignment = HorizontalAlignment.Center;
        baseText.HorizontalAlignment = HorizontalAlignment.Center;

        var grid = new Grid {
            RowDefinitions = {
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Auto },
            },
            HorizontalAlignment = HorizontalAlignment.Center,
            Margin = new(0, 0, 0, -fontSize * 0.25),
        };
        grid.Children.Add(annotation);
        grid.Children.Add(baseText);
        Grid.SetRow(annotation, 0);
        Grid.SetRow(baseText, 1);

        return new InlineUIContainer { Child = grid };
    }

    private static Microsoft.UI.Xaml.Controls.RichTextBlock CreateNestedRichTextBlock(
        IReadOnlyCollection<InlineToken> tokens,
        IReadOnlyDictionary<string, Task<Uri?>> emojis,
        double fontSize,
        HtmlConfig config) {
        var richTextBlock = new Microsoft.UI.Xaml.Controls.RichTextBlock {
            FontSize = fontSize,
            TextWrapping = TextWrapping.NoWrap,
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        var paragraph = new Paragraph();
        paragraph.Inlines.Add(RenderInlineChildren(new Span(), tokens, emojis, fontSize, config));
        richTextBlock.Blocks.Add(paragraph);
        return richTextBlock;
    }

    private static async Task WaitForDownloadComplete(Emoji control, Task<Uri?> task) {
        var downloaded = await task;
        control.Source = downloaded;
    }

    private static Inline CreateEmoji(string shortCode, IReadOnlyDictionary<string, Task<Uri?>> emojis, double fontSize) {
        if (emojis.TryGetValue(shortCode, out var sourceTask)) {
            var emojiControl = new Emoji {
                Width = fontSize,
                Height = fontSize,
                Margin = new(0, 0, 0, -fontSize * 0.15),
                Shortcode = shortCode,
            };
            if (sourceTask.IsCompletedSuccessfully) {
                emojiControl.Source = sourceTask.Result;
            } else if (!sourceTask.IsCompleted) {
                _ = WaitForDownloadComplete(emojiControl, sourceTask);
            }
            return new InlineUIContainer {
                Child = emojiControl,
            };
        } else {
            return new Run { Text = $":{shortCode}:" };
        }
    }

    extension(Microsoft.UI.Xaml.Controls.RichTextBlock richTextBlock) {
        public Html? Html {
            get => GetHtml(richTextBlock);
            set => SetHtml(richTextBlock, value);
        }
    }
}