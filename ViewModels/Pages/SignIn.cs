using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Models.Server;
using ViewModels.Interfaces;

namespace ViewModels.Pages;

public sealed partial class SignIn: ObservableObject, IPage {
    public bool CanPost => false;

    private Authentication? authentication = null;

    [ObservableProperty]
    public partial string Instance { set; get; } = string.Empty;
    [ObservableProperty]
    public partial Uri? OAuthUri { set; get; } = null;

    [RelayCommand]
    private async Task StartSignIn() {
        authentication = new Authentication(Instance.Trim());
        var oAuthUrlString = await authentication.OAuthUrl();
        if (Uri.TryCreate(oAuthUrlString, UriKind.Absolute, out var uri)) {
            OAuthUri = uri;
        } else {
            authentication = null;
        }
    }

    [RelayCommand]
    private void CheckSignInUri(string uri) {
        if (authentication is null) {
            return;
        }
        _ = authentication.CheckSignInUrl(uri);
    }
}
