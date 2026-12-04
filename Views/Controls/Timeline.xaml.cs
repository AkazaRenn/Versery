using DependencyPropertyGenerator;
using Microsoft.UI.Xaml.Controls;

namespace Views.Controls;

[DependencyProperty<ViewModels.Controls.Timeline>("ViewModel")]
internal sealed partial class Timeline: Grid {
    public Timeline() {
        InitializeComponent();
    }

    internal static double GetPosterAvatarScale(ViewModels.Controls.Timeline? viewModel) => ((viewModel?.Reblogger is null) && viewModel?.Content.IsReply == false) ? 1 : 0.9;
    internal static bool LoadReplyIconBorder(ViewModels.Controls.Timeline? viewModel) => (viewModel?.Reblogger is null) && (viewModel?.Content.IsReply == true);
}
