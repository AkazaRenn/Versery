using Views.Controls.Components;

namespace Views.Controls;

internal sealed partial class UserProfileButton: ImageButton {
    private readonly ViewModels.Controls.UserProfileButton viewModel = new();

    public Uri? AvatarUri {
        get => BitmapImage.UriSource;
        set => BitmapImage.UriSource = value;
    }

    public UserProfileButton() {
        InitializeComponent();
    }
}
