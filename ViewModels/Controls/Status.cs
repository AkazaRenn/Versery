using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Models.Utilities;
using System.Collections.ObjectModel;
using ViewModels.Abstractions;
using ViewModels.Extensions;
using ViewModels.Shared;

namespace ViewModels.Controls;

public sealed partial class Status: CachedViewModel<Status, Models.Entities.Status>, ICachedViewModel<Status, Models.Entities.Status> {
    public Account Poster { get; }
    public Status? Quote { get; }
    public DateTimeOffset CreatedAt { get; }
    public Uri? Uri { get; }
    public bool IsReply { get; }
    public ObservableCollection<MediaPreview> Media { get; } = [];

    [ObservableProperty]
    public partial Html? SpoilerText { get; private set; } = null;
    [ObservableProperty]
    public partial Html? PostBody { get; private set; } = null;
    [ObservableProperty]
    public partial bool CanBeReblogged { get; private set; } = true;
    [ObservableProperty]
    public partial bool IsReblogged { get; private set; } = false;
    [ObservableProperty]
    public partial bool IsFavourited { get; private set; } = false;
    [ObservableProperty]
    public partial bool IsBookmarked { get; private set; } = false;
    [ObservableProperty]
    public partial PreviewCard? Card { get; private set; } = null;
    [ObservableProperty]
    public partial bool Collapsed { get; set; } = false;
    [ObservableProperty]
    public partial bool MediaPreviewsHidden { get; set; } = true;

    [RelayCommand]
    public async Task ToggleReblogged() {
        IsReblogged = !IsReblogged;
        var status = await client.ReblogStatus(Id, IsReblogged);
        IsReblogged = status?.Reblogged ?? !IsReblogged;
    }

    [RelayCommand]
    public async Task ToggleFavourited() {
        IsFavourited = !IsFavourited;
        var status = await client.FavouriteStatus(Id, IsFavourited);
        IsFavourited = status?.Favourited ?? !IsFavourited;
    }

    private Status(Models.Entities.Status status, int version) : base(status, version) {
        Poster = Account.Create(status.Account, version);
        if (!string.IsNullOrWhiteSpace(status.Quote)) {
            Quote = Create(status.Quote, version);
        }
        CreatedAt = status.CreatedAt;
        if (Uri.TryCreate(status.Uri, UriKind.Absolute, out var uri)) {
            Uri = uri;
        }
        IsReply = !string.IsNullOrWhiteSpace(status.InReplyToId);
        Collapsed = !string.IsNullOrEmpty(status.SpoilerText);
        MediaPreviewsHidden = status.Sensitive;
    }

    protected override void Apply(Models.Entities.Status status, int version) {
        CanBeReblogged = status.Visibility < Models.Server.Entities.StatusVisibilityEnum.Private;
        IsReblogged = status.Reblogged is true;
        IsFavourited = status.Favourited is true;
        IsBookmarked = status.Bookmarked is true;

        bool postBodyChanged = PostBody?.RawText != status.Content;
        bool spoilerTextChanged = !string.IsNullOrEmpty(status.SpoilerText) && SpoilerText?.RawText != status.SpoilerText;
        if (postBodyChanged || spoilerTextChanged) {
            var emojis = status.Emojis.Dictionary;
            if (postBodyChanged) {
                PostBody = new(status.Content, emojis);
            }
            if (spoilerTextChanged) {
                SpoilerText = new(status.SpoilerText, emojis, isPlainText: true);
            }
        }
        if (string.IsNullOrEmpty(status.SpoilerText) && SpoilerText is not null) {
            Collapsed = false;
            SpoilerText = null;
        }

        var attachments = status.MediaAttachments.ToArray();
        int i = 0;
        for (; i < Media.Count && i < attachments.Length; i++) {
            Media[i].Apply(attachments[i]);
        }
        for (; i < attachments.Length; i++) {
            Media.Add(new MediaPreview(attachments[i]));
        }
        while (Media.Count > attachments.Length) {
            Media.RemoveAt(Media.Count - 1);
        }

        if (status.Card is null) {
            Card = null;
        } else if (Card is null) {
            Card = new PreviewCard(status.Card);
        } else {
            Card.Apply(status.Card);
        }
    }

    protected override void UpdateNestedCachedViewModels(int version) {
        Poster.Update(version);
        if (Quote?.Version != version) {
            Quote?.Update(version);
        }
    }

    internal void DownloadMedia(bool downloadQuoteMedia = true) {
        Poster.DownloadAvatar();
        Card?.DownloadImage();
        foreach (var media in Media) {
            media.Download();
        }
        if (downloadQuoteMedia) {
            Quote?.DownloadMedia(false);
        }
    }

    static Status ICachedViewModel<Status, Models.Entities.Status>.New(Models.Entities.Status status, int version) => new(status, version);
    public static Models.Entities.Status GetEntity(string id) => client.GetStatus(id) ?? throw new InvalidOperationException($"Status {id} was not found.");
}
