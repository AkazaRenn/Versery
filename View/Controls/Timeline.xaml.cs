using DependencyPropertyGenerator;
using Microsoft.UI.Xaml.Controls;

namespace View.Controls;

[DependencyProperty<ViewModel.Controls.Timeline>("ViewModel")]
internal sealed partial class Timeline: Grid {
    public Timeline() {
        InitializeComponent();
    }

    internal static double GetPosterAvatarScale(ViewModel.Controls.Timeline? viewModel) => ((viewModel?.Reblogger is null) && viewModel?.Content.IsReply == false) ? 1 : 0.9;
    internal static bool LoadReplyIconBorder(ViewModel.Controls.Timeline? viewModel) => (viewModel?.Reblogger is null) && (viewModel?.Content.IsReply == true);
}
