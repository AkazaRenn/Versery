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
        NotificationType.Status => Icon.DocumentText,
        NotificationType.Reblog => Icon.ArrowRepeatAll,
        NotificationType.Follow => Icon.Add,
        NotificationType.Follow_request => Icon.Hourglass,
        NotificationType.Favourite => Icon.Star,
        NotificationType.Poll => Icon.Poll,
        NotificationType.Update => Icon.Edit,
        NotificationType.Admin_sign_up => Icon.AddStarburst,
        NotificationType.Admin_report => Icon.Flag,
        NotificationType.Severed_relationships => Icon.HeartBroken,
        NotificationType.Moderation_warning => Icon.Gavel,
        NotificationType.Quote => Icon.TextQuote,
        NotificationType.Quoted_update => Icon.Edit,
        _ => Icon.Question,
    };
    internal static Brush GetTypeBackgroundBrush(NotificationType type) => type switch {
        NotificationType.Mention => Brushes.Mention,
        NotificationType.Status => Brushes.Status,
        NotificationType.Reblog => Brushes.Reblog,
        NotificationType.Follow => Brushes.Follow,
        NotificationType.Follow_request => Brushes.Follow,
        NotificationType.Favourite => Brushes.Favourite,
        NotificationType.Poll => Brushes.Poll,
        NotificationType.Update => Brushes.Update,
        NotificationType.Admin_sign_up => Brushes.AdminSignUp,
        NotificationType.Admin_report => Brushes.AdminReport,
        NotificationType.Severed_relationships => Brushes.SeveredRelationships,
        NotificationType.Moderation_warning => Brushes.ModerationWarning,
        NotificationType.Quote => Brushes.Quote,
        NotificationType.Quoted_update => Brushes.QuotedUpdate,
        _ => (SolidColorBrush)Application.Current.Resources["SystemControlBackgroundAccentBrush"],
    };
    internal static int GetSupplementalContentRichTextBlockMaxLines(NotificationType type) => type switch {
        NotificationType.Reblog => 2,
        NotificationType.Favourite => 2,
        NotificationType.Quote => 2,
        _ => 0,
    };
    internal static bool LoadInfoGrid(NotificationType type) => type switch {
        NotificationType.Unknown => true,
        _ => false,
    };
    internal static bool LoadStatus(NotificationType type) => type switch {
        NotificationType.Mention => true,
        NotificationType.Status => true,
        NotificationType.Poll => true,
        NotificationType.Update => true,
        NotificationType.Admin_report => true,
        NotificationType.Quoted_update => true,
        _ => false,
    };
    internal static string GetInfoTextBlockText(NotificationType type) => type switch {
        NotificationType.Unknown => Strings.Resources.L("Controls_Notification_UnknownTextBlock/Text"),
        _ => String.Empty,
    };

    public Notification() {
        InitializeComponent();
    }
}
