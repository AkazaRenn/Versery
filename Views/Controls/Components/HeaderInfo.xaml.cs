using Microsoft.UI.Xaml.Controls;
using ViewModels.Extensions;
using Views.Extensions;

namespace Views.Controls.Components;

internal sealed partial class HeaderInfo: Grid {
    public new double Height {
        get => base.Height;
        set => base.Height = AvatarButton.Height = AvatarButton.Width = value;
    }
    public Uri Avatar {
        get => AvatarButtonBitmapImage.UriSource;
        set => AvatarButtonBitmapImage.UriSource = value;
    }
    public double AvatarScale {
        get => AvatarScaleTransform.ScaleX;
        set => AvatarScaleTransform.ScaleX = AvatarScaleTransform.ScaleY = value;
    }
    public double AvatarScaleCenter {
        get => AvatarScaleTransform.CenterX;
        set => AvatarScaleTransform.CenterX = AvatarScaleTransform.CenterY = value;
    }
    public Html? DisplayName {
        get => DisplayNameRichTextBlock.Html;
        set => DisplayNameRichTextBlock.Html = value;
    }
    public string Time {
        get => TimeTextBlock.Text;
        set => TimeTextBlock.Text = value;
    }
    public string Account {
        get => AccountTextBlock.Text;
        set => AccountTextBlock.Text = value;
    }
    public double PrimaryFontSize {
        get => DisplayNameRichTextBlock.FontSize;
        set => DisplayNameRichTextBlock.FontSize = value;
    }
    public double SecondaryFontSize {
        get => AccountTextBlock.FontSize;
        set => AccountTextBlock.FontSize = TimeTextBlock.FontSize = value;
    }

    public HeaderInfo() {
        InitializeComponent();
    }
}
