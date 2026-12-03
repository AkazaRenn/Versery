using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Model.Utilities;
using System.Collections.ObjectModel;
using ViewModel.Abstractions;
using ViewModel.Extensions;
using ViewModel.Shared;

namespace ViewModel.Controls;

public sealed partial class Status: CachedViewModel<Status, Model.Entities.Status>, ICachedViewModel<Status, Model.Entities.Status> {
    public Account Poster { get; }
    public Status? Quote { get; } = null;
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.MinValue;
    public Uri? Uri { get; } = null;
    public bool IsReply { get; } = false;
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

    private Status(Model.Entities.Status status, int version) : base(status, version) {
        Poster = Account.Create(status.Account, version);
        if ((!string.IsNullOrWhiteSpace(status.Quote)) &&
            (status.Quote != Id)) {
            Quote = Create(status.Quote, version);
        }
        CreatedAt = status.CreatedAt;
        Uri = Uri.TryCreate(status.Uri, UriKind.Absolute, out var uri) ? uri : null;
        IsReply = !string.IsNullOrWhiteSpace(status.InReplyToId);
        Collapsed = !string.IsNullOrEmpty(status.SpoilerText);
        MediaPreviewsHidden = status.Sensitive;
    }

    protected override void Apply(Model.Entities.Status status, int version) {
        CanBeReblogged = status.Visibility < Model.Server.Entities.StatusVisibilityEnum.Private;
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
        if (Quote?.Id != Id) {
            Quote?.Update(version);
        }
    }

    internal void DownloadMedia() {
        Poster.DownloadAvatar();
        Card?.DownloadImage();
        foreach (var media in Media) {
            media.Download();
        }
        if (Quote?.Id != Id) {
            Quote?.DownloadMedia();
        }
    }

    static Status ICachedViewModel<Status, Model.Entities.Status>.New(Model.Entities.Status status, int version) => new(status, version);
    public static Model.Entities.Status GetEntity(string id) => client.GetStatus(id) ?? throw new InvalidOperationException($"Status {id} was not found.");
}
