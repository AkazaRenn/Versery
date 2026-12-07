using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using Models;
using Models.DataPersistence;
using Models.Utilities;
using ViewModels.Interfaces;

namespace ViewModels;

public sealed partial class MainWindow: ObservableObject, IRecipient<Messages.SignInRequested>, IRecipient<Messages.SignInCompleted> {
    private readonly Client client = Models.Services.Get<Client>();

    public event Action<Enumerations.Page, string?>? NavigationRequested;

    [ObservableProperty]
    public partial Uri? Avatar { get; set; }
    [ObservableProperty]
    public partial bool PostEnabled { get; set; } = false;

    public void Navigated(IPage page) {
        PostEnabled = page.CanPost;
    }

    void IRecipient<Messages.SignInRequested>.Receive(Messages.SignInRequested _) {
        NavigationRequested?.Invoke(Enumerations.Page.SignIn, null);
    }

    void IRecipient<Messages.SignInCompleted>.Receive(Messages.SignInCompleted message) {
        NavigationRequested?.Invoke(Enumerations.Page.Home, null);
        _ = UpdateInfo();
    }

    public MainWindow() {
        StrongReferenceMessenger.Default.Register<Messages.SignInRequested>(this);
        StrongReferenceMessenger.Default.Register<Messages.SignInCompleted>(this);
        _ = UpdateInfo();
    }

    private async Task UpdateInfo() {
        var signedIn = client.SignedIn;
        PostEnabled = signedIn;
        if (signedIn) {
            if (client.UserInfo?.Account?.Avatar is { } uri) {
                Avatar = await Cache.Get(uri);
            }
        }
    }
}
