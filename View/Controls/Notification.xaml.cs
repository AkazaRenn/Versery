using FluentIcons.Common;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using View.Utilities;
using ViewModel.Enumerations;

namespace View.Controls;

internal sealed partial class Notification: StackPanel {
    public ViewModel.Controls.Notification? ViewModel {
        get;
        set {
            if (field != value) {
                field = value;
                Bindings.Update();
            }
        }
    }

    internal static string GetRemainingNotificationsCount(int RemainingNotificationsCount) => $"+{RemainingNotificationsCount}";
    internal static Icon GetTypeIcon(NotificationType type) => type switch {
        NotificationType.Mention => Icon.Mention,
        // NotificationType.Status => ,
        // NotificationType.Reblog => ,
        NotificationType.Follow => Icon.Add,
        // NotificationType.Follow_request => ,
        NotificationType.Favourite => Icon.Star,
        // NotificationType.Poll => ,
        // NotificationType.Update => ,
        // NotificationType.Admin_sign_up => ,
        // NotificationType.Admin_report => ,
        // NotificationType.Severed_relationships => ,
        // NotificationType.Moderation_warning => ,
        // NotificationType.Quote => ,
        // NotificationType.Quoted_update => ,
        // NotificationType.Added_to_collection => ,
        // NotificationType.Collection_update => ,
        _ => Icon.Question,
    };
    internal static Brush GetTypeBackgroundBrush(NotificationType type) => type switch {
        NotificationType.Mention => Brushes.Reply,
        // NotificationType.Status => ,
        // NotificationType.Reblog => ,
        // NotificationType.Follow => ,
        // NotificationType.Follow_request => ,
        NotificationType.Favourite => Brushes.Favourite,
        // NotificationType.Poll => ,
        // NotificationType.Update => ,
        // NotificationType.Admin_sign_up => ,
        // NotificationType.Admin_report => ,
        // NotificationType.Severed_relationships => ,
        // NotificationType.Moderation_warning => ,
        // NotificationType.Quote => ,
        // NotificationType.Quoted_update => ,
        // NotificationType.Added_to_collection => ,
        // NotificationType.Collection_update => ,
        _ => (SolidColorBrush)Application.Current.Resources["SystemControlBackgroundAccentBrush"],
    };
    internal static Brush GetTypeForegroundBrush(NotificationType type) => type switch {
        NotificationType.Mention => Brushes.ReplyForeground,
        // NotificationType.Status => ,
        // NotificationType.Reblog => ,
        // NotificationType.Follow => ,
        // NotificationType.Follow_request => ,
        NotificationType.Favourite => Brushes.FavouriteForeground,
        // NotificationType.Poll => ,
        // NotificationType.Update => ,
        // NotificationType.Admin_sign_up => ,
        // NotificationType.Admin_report => ,
        // NotificationType.Severed_relationships => ,
        // NotificationType.Moderation_warning => ,
        // NotificationType.Quote => ,
        // NotificationType.Quoted_update => ,
        // NotificationType.Added_to_collection => ,
        // NotificationType.Collection_update => ,
        _ => (SolidColorBrush)Application.Current.Resources["TextFillColorPrimaryBrush"],
    };
    internal static int GetSupplementalContentRichTextBlockMaxLines(NotificationType type) => type switch {
        NotificationType.Reblog => 2,
        NotificationType.Favourite => 2,
        _ => 0,
    };
    internal static bool LoadInfoTextBlock(NotificationType type) => type switch {
        NotificationType.Unknown => true,
        NotificationType.Follow => true,
        _ => false,
    };
    internal static string GetInfoTextBlockText(NotificationType type) => type switch {
        NotificationType.Unknown => Strings.Resources.L("Controls_Notification_UnknownTextBlock/Text"),
        NotificationType.Follow => Strings.Resources.L("Controls_Notification_FollowTextBlock/Text"),
        _ => String.Empty,
    };

    public Notification() {
        InitializeComponent();
    }
}
