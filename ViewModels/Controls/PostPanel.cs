using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.WinUI.Collections;
using Models;
using Models.Server.Entities;
using Models.Utilities;
using System.Collections.ObjectModel;
using System.Globalization;
using ViewModels.Enumerations;
using ViewModels.Shared;

namespace ViewModels.Controls;

public sealed partial class PostPanel: ObservableObject {
    private readonly Client client = Models.Services.Get<Client>();
    private bool allEmojisLoaded = false;

    [ObservableProperty]
    public partial bool IsEnabled { get; private set; } = true;

    [ObservableProperty]
    public partial Visibility Visibility { get; set; } = Visibility.Public;
    [RelayCommand]
    public void SetVisibility(Visibility visibility) => Visibility = visibility;

    [ObservableProperty]
    public partial string Language { get; set; } = string.Empty;
    [RelayCommand]
    public void SetLanguage(string language) => Language = language;
    public static CultureInfo[] LanguageList => Constants.LanguageList;

    private async void SetDefaultProperties() {
        var account = await client.AccountTask;
        if (account is not null) {
            Visibility = account.Source.Privacy.Client;
            Language = account.Source.Language ?? Language;
        }
    }

    public string SpoilerText { get; set; } = string.Empty;

    public AdvancedCollectionView EmojisView { get; }
    private readonly ObservableCollection<Emoji> emojis = [];
    public string EmojiFilter {
        get;
        set {
            if (field != value) {
                field = value;
                UpdateEmojiFilter(value);
            }
        }
    } = string.Empty;
    public async void UpdateEmojiFilter(string filter) {
        await Task.Delay(200);
        if (EmojiFilter == filter) {
            EmojisView.Refresh();
        }
    }
    public void LoadInitialEmojis() {
        if (emojis.Count == 0) {
            LoadMoreEmojis();
        }
    }
    public async void LoadMoreEmojis() {
        if (allEmojisLoaded) {
            return;
        }
        const int emojiBatchSize = 30;
        var serverEmojis = await client.EmojisTask;
        var emojisToAdd = serverEmojis.Skip(emojis.Count).Take(emojiBatchSize);
        foreach (var emoji in emojisToAdd) {
            emojis.Add(new Emoji(emoji.Shortcode, emoji.Url));
        }
        allEmojisLoaded = serverEmojis.Count <= emojis.Count;
    }
    public void OnEmojiRealized(int index) {
        if ((index >= 0) &&
            (index < EmojisView.Count)) {
            ((Emoji)EmojisView[index]).Load();
        }
        if (index >= (EmojisView.Count - 1)) {
            LoadMoreEmojis();
        }
    }

    public async Task Post(string content) {
        if (string.IsNullOrWhiteSpace(content)) {
            return;
        }
        IsEnabled = false;
        var textStatus = new TextStatus(
            inReplyToId: null,
            language: Language,
            quoteApprovalPolicy: null,
            quotedStatusId: null,
            scheduledAt: null,
            sensitive: false,
            spoilerText: SpoilerText,
            status: content,
            visibility: Visibility.Server
        );
        await client.PostStatus(textStatus);
        IsEnabled = true;
    }

    public PostPanel() {
        SetDefaultProperties();
        EmojisView = new(emojis) {
            Filter = x => ((Emoji)x).Shortcode.Contains(EmojiFilter, StringComparison.OrdinalIgnoreCase),
        };
    }
}
