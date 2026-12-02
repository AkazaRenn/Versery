using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace ViewModel.Extensions;

public sealed class Html(string rawText, IReadOnlyDictionary<string, Task<Uri?>> emojis, bool isPlainText = false) {
    public string RawText { get; } = rawText;
    public ContentToken ContentToken { get; } = string.IsNullOrEmpty(rawText)
        ? new([])
        : TokenizeHtml(rawText, isPlainText);
    public IReadOnlyDictionary<string, Task<Uri?>> Emojis { get; } =
        new ReadOnlyDictionary<string, Task<Uri?>>(new Dictionary<string, Task<Uri?>>(emojis));

    private static ContentToken TokenizeHtml(string rawText, bool isPlainText) {
        if (isPlainText) {
            return TextContent(rawText);
        }

        var document = new HtmlParser().ParseDocument(rawText);
        return document.Body is { ChildNodes.Length: > 0 } body
            ? new ContentToken([.. TokenizeBlocks(body.ChildNodes, 0, 0)])
            : TextContent(rawText);
    }

    private static ContentToken TextContent(string text) => new([
        new ParagraphToken([.. TokenizeTextWithEmoji(text)]),
    ]);

    private static bool IsBlockElement(IElement element) => element.LocalName is
        "p" or "pre" or "blockquote" or "ul" or "ol" or "li";

    private static List<ParagraphToken> TokenizeBlocks(IEnumerable<INode> nodes, int listDepth, int quoteDepth) {
        var paragraphs = new List<ParagraphToken>();
        var inlines = new List<InlineToken>();

        foreach (var node in nodes) {
            if (node is not IElement element || !IsBlockElement(element)) {
                inlines.AddRange(TokenizeInline(node));
                continue;
            }

            FlushInlines();
            switch (element.LocalName) {
            case "p":
                if (element.ClassList.Contains("quote-inline")) {
                    break;
                }
                paragraphs.Add(new ParagraphToken([.. TokenizeInlineChildren(element)], listDepth, quoteDepth));
                break;
            case "pre":
                paragraphs.Add(new ParagraphToken(
                    [.. TokenizeInlineChildren(element, preserveWhitespace: true)],
                    listDepth,
                    quoteDepth,
                    IsCodeBlock: true));
                break;
            case "blockquote":
                paragraphs.AddRange(TokenizeBlocks(element.ChildNodes, listDepth, quoteDepth + 1));
                break;
            case "ul" or "ol":
                paragraphs.AddRange(TokenizeList(element, listDepth, quoteDepth));
                break;
            case "li":
                paragraphs.AddRange(TokenizeBlocks(element.ChildNodes, listDepth, quoteDepth));
                break;
            }
        }

        FlushInlines();
        return paragraphs;

        void FlushInlines() {
            if (inlines.Any(inline => inline is not TextToken text || !string.IsNullOrWhiteSpace(text.Text))) {
                paragraphs.Add(new ParagraphToken([.. inlines], listDepth, quoteDepth));
            }
            inlines.Clear();
        }
    }

    private static List<ParagraphToken> TokenizeList(IElement list, int parentListDepth, int quoteDepth) {
        var paragraphs = new List<ParagraphToken>();
        var items = list.Children.Where(child => child.LocalName == "li").ToArray();
        var listDepth = parentListDepth + 1;
        var ordered = list.LocalName == "ol";
        var reversed = ordered && list.HasAttribute("reversed");
        var number = long.TryParse(
            list.GetAttribute("start"),
            NumberStyles.Integer,
            CultureInfo.InvariantCulture,
            out var start)
            ? start
            : reversed ? items.Length : 1;

        foreach (var item in items) {
            if (ordered && long.TryParse(
                    item.GetAttribute("value"),
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out var value)) {
                number = value;
            }

            var itemParagraphs = TokenizeBlocks(item.ChildNodes, listDepth, quoteDepth);
            if (itemParagraphs.Count == 0 || itemParagraphs[0].ListDepth > listDepth) {
                itemParagraphs.Insert(0, new ParagraphToken([], listDepth, quoteDepth));
            }

            var marker = ordered ? $"{number.ToString(CultureInfo.InvariantCulture)}. " : "• ";
            itemParagraphs[0] = itemParagraphs[0] with { Marker = marker };
            paragraphs.AddRange(itemParagraphs);
            number += reversed ? -1 : 1;
        }

        return paragraphs;
    }

    private static List<InlineToken> TokenizeInlineChildren(IElement element, bool preserveWhitespace = false) {
        var tokens = new List<InlineToken>(element.ChildNodes.Length);
        foreach (var child in element.ChildNodes) {
            tokens.AddRange(TokenizeInline(child, preserveWhitespace));
        }
        return tokens;
    }

    private static List<InlineToken> TokenizeInline(INode node, bool preserveWhitespace = false) {
        if (node is IText text) {
            return preserveWhitespace
                ? TokenizePreservedWhitespace(text.Text)
                : TokenizeTextWithEmoji(text.Text);
        }

        if (node is not IElement element) {
            return [];
        }

        if (element.ClassList.Contains("invisible")) {
            return [];
        }

        return element.LocalName switch {
            "br" => [new LineBreakToken()],
            "b" or "strong" => [new BoldToken([.. TokenizeInlineChildren(element, preserveWhitespace)])],
            "i" or "em" => [new ItalicToken([.. TokenizeInlineChildren(element, preserveWhitespace)])],
            "u" => [new UnderlineToken([.. TokenizeInlineChildren(element, preserveWhitespace)])],
            "del" or "s" => [new StrikethroughToken([.. TokenizeInlineChildren(element, preserveWhitespace)])],
            "code" => [new CodeToken([.. TokenizeInlineChildren(element, preserveWhitespace: true)])],
            "ruby" => [new RubyToken([.. TokenizeInlineChildren(element, preserveWhitespace)])],
            "rt" => [new RubyTextToken([.. TokenizeInlineChildren(element, preserveWhitespace)])],
            "rp" => [new RubyFallbackToken([.. TokenizeInlineChildren(element, preserveWhitespace)])],
            "a" when !string.IsNullOrEmpty(element.GetAttribute("href")) =>
                [new HyperlinkToken(element.GetAttribute("href")!, [.. TokenizeInlineChildren(element, preserveWhitespace)])],
            // Mastodon uses span for emoji wrappers, quote-inline, ellipsis, and language metadata.
            "span" or "a" => TokenizeInlineChildren(element, preserveWhitespace),
            _ => TokenizeInlineChildren(element, preserveWhitespace),
        };
    }

    private static List<InlineToken> TokenizePreservedWhitespace(string text) {
        var tokens = new List<InlineToken>();
        var lines = text.Split('\n');
        for (var i = 0; i < lines.Length; i++) {
            if (i > 0) {
                tokens.Add(new LineBreakToken());
            }
            tokens.Add(new TextToken(lines[i].TrimEnd('\r')));
        }
        return tokens;
    }

    private static List<InlineToken> TokenizeTextWithEmoji(string rawText) {
        var tokens = new List<InlineToken>();
        var text = new StringBuilder();
        var index = 0;

        while (index < rawText.Length) {
            if (rawText[index] != ':') {
                text.Append(rawText[index++]);
                continue;
            }

            var startIndex = index;
            if (!TryReadEmojiShortcode(rawText, ref index, out var shortCode)) {
                text.Append(rawText, startIndex, index - startIndex);
                continue;
            }

            FlushText();
            tokens.Add(new EmojiToken(shortCode));
        }

        FlushText();
        return tokens;

        void FlushText() {
            if (text.Length == 0) {
                return;
            }
            tokens.Add(new TextToken(text.ToString()));
            text.Clear();
        }
    }

    private static bool TryReadEmojiShortcode(string rawText, ref int index, out string shortCode) {
        shortCode = string.Empty;
        var startIndex = index;
        var cursor = startIndex + 1;
        while (cursor < rawText.Length) {
            var ch = rawText[cursor];
            if (!(char.IsLetterOrDigit(ch) || ch is '_' or '-')) {
                break;
            }
            cursor++;
        }

        if (cursor == startIndex + 1 || cursor == rawText.Length || rawText[cursor] != ':') {
            index = cursor;
            return false;
        }

        shortCode = rawText[(startIndex + 1)..cursor];
        index = cursor + 1;
        return true;
    }
}

public abstract record InlineToken;
public sealed record TextToken(string Text) : InlineToken;
public sealed record EmojiToken(string Shortcode) : InlineToken;
public sealed record LineBreakToken : InlineToken;
public sealed record BoldToken(ImmutableArray<InlineToken> Children) : InlineToken;
public sealed record ItalicToken(ImmutableArray<InlineToken> Children) : InlineToken;
public sealed record UnderlineToken(ImmutableArray<InlineToken> Children) : InlineToken;
public sealed record StrikethroughToken(ImmutableArray<InlineToken> Children) : InlineToken;
public sealed record CodeToken(ImmutableArray<InlineToken> Children) : InlineToken;
public sealed record RubyToken(ImmutableArray<InlineToken> Children) : InlineToken;
public sealed record RubyTextToken(ImmutableArray<InlineToken> Children) : InlineToken;
public sealed record RubyFallbackToken(ImmutableArray<InlineToken> Children) : InlineToken;
public sealed record HyperlinkToken(string Href, ImmutableArray<InlineToken> Children) : InlineToken;

public sealed record ParagraphToken(
    ImmutableArray<InlineToken> Inlines,
    int ListDepth = 0,
    int QuoteDepth = 0,
    string? Marker = null,
    bool IsCodeBlock = false);
public sealed record ContentToken(ImmutableArray<ParagraphToken> Paragraphs);
