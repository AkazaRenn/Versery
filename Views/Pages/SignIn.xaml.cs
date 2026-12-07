using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using ViewModels.Interfaces;
using Views.Interfaces;

namespace Views.Pages;

internal sealed partial class SignIn: Page, INavigationPage {
    private readonly ViewModels.Pages.SignIn viewModel = new();
    public IPage ViewModel => viewModel;

    public SignIn() {
        InitializeComponent();
    }

    private async void Pages_Unloaded(object sender, RoutedEventArgs e) {
        var webView = WebView;
        if (webView.CoreWebView2 != null) {
            await webView.CoreWebView2.Profile.ClearBrowsingDataAsync();
        }
        webView.Close();
    }

    private void WebView_NavigationStarting(WebView2 sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationStartingEventArgs args) {
        if (viewModel?.CheckSignInUriCommand.CanExecute(args.Uri) == true) {
            viewModel.CheckSignInUriCommand.Execute(args.Uri);
        }
    }

    public async Task OnNavigationReInvoke() { }

    public static Type Type => typeof(SignIn);

    private void WebView_Loading(FrameworkElement sender, object args) {
        ProgressBar.Visibility = Visibility.Visible;
    }

    private void WebView_Loaded(object sender, RoutedEventArgs e) {
        ProgressBar.Visibility = Visibility.Collapsed;
    }
}
