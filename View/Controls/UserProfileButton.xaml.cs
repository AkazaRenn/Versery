using View.Controls.Components;

namespace View.Controls;

internal sealed partial class UserProfileButton: ImageButton {
    private readonly ViewModel.Controls.UserProfileButton viewModel = new();

    public Uri? AvatarUri {
        get => BitmapImage.UriSource;
        set => BitmapImage.UriSource = value;
    }

    public UserProfileButton() {
        InitializeComponent();
    }
}
