using DependencyPropertyGenerator;
using FluentIcons.Common;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;
using System.Numerics;
using Views.Utilities;

namespace Views.Controls;

[DependencyProperty<ViewModels.Controls.Status>("ViewModel")]
[DependencyProperty<bool>("ShowQuote")]
internal sealed partial class Status: Grid {
    partial void OnViewModelChanged() {
        postBodyGridStoryboard.Stop();
    }

    public double AvatarSize {
        get => HeaderInfo.Height;
        set => HeaderInfo.Height = value;
    }
    public double AvatarScale {
        get => HeaderInfo.AvatarScale;
        set => HeaderInfo.AvatarScale = value;
    }
    public double AvatarScaleCenter {
        get => HeaderInfo.AvatarScaleCenter;
        set => HeaderInfo.AvatarScaleCenter = value;
    }
    public double DisplayNameFontSize {
        get => HeaderInfo.PrimaryFontSize;
        set => HeaderInfo.PrimaryFontSize = value;
    }
    public double PosterAccountFontSize {
        get => HeaderInfo.SecondaryFontSize;
        set => HeaderInfo.SecondaryFontSize = value;
    }
    public double PostBodyLeftMargin {
        get => ContentStackPanel.Margin.Left;
        set => ContentStackPanel.Margin = new(value, 0, 0, 0);
    }
    public double PostBodyFontSize {
        get => PostBodyRichTextBlock.FontSize;
        set => PostBodyRichTextBlock.FontSize = value;
    }
    public bool ReactButtons { get; set; } = false;

    private void ShowSpoilerButtonIcon_SizeChanged(object sender, SizeChangedEventArgs e) {
        ShowSpoilerButtonIcon.CenterPoint = new Vector3((float)ShowSpoilerButtonIcon.ActualWidth / 2, (float)ShowSpoilerButtonIcon.ActualHeight / 2, 0);
    }
    internal static Vector3 GetShowSpoilerButtonIconScale(bool collapsed) => collapsed ? new(1, 1, 1) : new(1, -1, 1);
    private void ShowSpoilerButton_Click(object sender, RoutedEventArgs e) {
        if (ViewModel?.Collapsed is true) {
            ViewModel?.Collapsed = false;
            AnimatePostBodyGrid(true);
        } else {
            ViewModel?.Collapsed = true;
            AnimatePostBodyGrid(false);
        }
    }

    internal static double GetPostBodyGridInitialHeight(ViewModels.Controls.Status? viewModel) => viewModel?.Collapsed is true ? 0 : double.PositiveInfinity;
    internal static double GetPostBodyGridInitialOpacity(ViewModels.Controls.Status? viewModel) => viewModel?.Collapsed is true ? 0 : 1;
    private void PostBodyRichTextBlock_SizeChanged(object sender, SizeChangedEventArgs e) {
        if (ViewModel?.SpoilerText is not null) {
            return;
        }
        if (!CollapsePostBodyButton.IsEnabled) {
            return;
        }

        const double MaxPostBodyHeight = 500;
        const double CollapsedPostBodyHeight = 360;

        if (PostBodyRichTextBlock.DesiredSize.Height > MaxPostBodyHeight) {
            PostBodyGrid.MaxHeight = CollapsedPostBodyHeight;
            CollapsePostBodyButton.Visibility = Visibility.Visible;
            CollapsePostBodyButton.Opacity = 1;
            PostBodyGridOpacityMaskView.OpacityMask ??= new Rectangle() {
                Fill = Brushes.CollapsedStatusOpacityMaskBrush,
            };
        } else {
            PostBodyGrid.MaxHeight = double.PositiveInfinity;
            CollapsePostBodyButton.Visibility = Visibility.Collapsed;
            CollapsePostBodyButton.Opacity = 0;
            PostBodyGridOpacityMaskView.OpacityMask = null;
        }
    }
    private void CollapsePostBodyButton_Click(object sender, RoutedEventArgs e) {
        CollapsePostBodyButton.IsEnabled = false;
        AnimatePostBodyGrid(true);
    }
    private readonly Storyboard postBodyGridStoryboard = new();
    private readonly CubicEase postBodyGridEasingFunction = new() {
        EasingMode = EasingMode.EaseOut,
    };
    private readonly DoubleAnimation postBodyGridMaxHeightAnimation;
    private readonly DoubleAnimation postBodyGridOpacityAnimation;
    private readonly DoubleAnimation collapsePostBodyButtonOpacityAnimation;
    private void PostBodyGridStoryboard_Completed(object? sender, object e) {
        if (PostBodyGrid.MaxHeight != 0) {
            PostBodyGrid.MaxHeight = double.PositiveInfinity;
            CollapsePostBodyButton.Visibility = Visibility.Collapsed;
            PostBodyGridOpacityMaskView.OpacityMask = null;
        }
    }
    private void AnimatePostBodyGrid(bool expand) {
        double currentGridHeight = PostBodyGrid.ActualHeight;
        double currentGridMaxHeight = PostBodyGrid.MaxHeight;
        double currentGridOpacity = PostBodyGrid.Opacity;
        double currentCollapsePostBodyButtonOpacity = CollapsePostBodyButton.Opacity;

        postBodyGridStoryboard.Stop();
        if (expand) {
            double targetHeight = PostBodyRichTextBlock.DesiredSize.Height;

            postBodyGridMaxHeightAnimation.From = Math.Max(currentGridMaxHeight, targetHeight - Utilities.Transitions.MaxTransitionDistance);
            postBodyGridMaxHeightAnimation.To = targetHeight;

            postBodyGridOpacityAnimation.From = currentGridOpacity;
            postBodyGridOpacityAnimation.To = 1;

            collapsePostBodyButtonOpacityAnimation.From = currentCollapsePostBodyButtonOpacity;

            ((PostBodyGridOpacityMaskView.OpacityMask as Rectangle)?.Fill as Brushes.FadeOutBrush)?.MoveOut();
        } else {
            postBodyGridMaxHeightAnimation.From = Math.Min(currentGridHeight, Utilities.Transitions.MaxTransitionDistance);
            postBodyGridMaxHeightAnimation.To = 0;

            postBodyGridOpacityAnimation.From = currentGridOpacity;
            postBodyGridOpacityAnimation.To = 0;

            collapsePostBodyButtonOpacityAnimation.From = 0;
        }

        postBodyGridStoryboard.Begin();
    }

    internal static bool GetLoadQuote(ViewModels.Controls.Status? quote, bool showQuote) => showQuote && (quote is not null);
    internal static bool GetLoadNestedQuoteBlock(ViewModels.Controls.Status? quote, bool showQuote) => (!showQuote) && (quote is not null);
    internal static Thickness ReactButtonPadding => new(4, 4, 4, 4);
    internal static double ReactButtonFontSize => 16;
    internal static Vector3 GetFacouriteIconScale(bool isFavourited) => isFavourited ? Vector3.One : Vector3.Zero;
    internal static Vector3 FavouriteIconCenterPoint => new(8, 8, 0);
    internal static Icon GetReblogIcon(bool canBeReblogged) => canBeReblogged ? Icon.ArrowRepeatAll : Icon.ArrowRepeatAllOff;
    internal static IconVariant GetFavouriteIconVariant(bool favourited) => favourited ? IconVariant.Color : IconVariant.Regular;

    public Status() {
        InitializeComponent();

        postBodyGridMaxHeightAnimation = new() {
            Duration = Utilities.Transitions.DefaultDuration,
            EasingFunction = postBodyGridEasingFunction,
            EnableDependentAnimation = true,
        };
        Storyboard.SetTarget(postBodyGridMaxHeightAnimation, PostBodyGrid);
        Storyboard.SetTargetProperty(postBodyGridMaxHeightAnimation, "MaxHeight");
        postBodyGridStoryboard.Children.Add(postBodyGridMaxHeightAnimation);

        postBodyGridOpacityAnimation = new() {
            Duration = Utilities.Transitions.DefaultDuration,
            EasingFunction = postBodyGridEasingFunction,
        };
        Storyboard.SetTarget(postBodyGridOpacityAnimation, PostBodyGrid);
        Storyboard.SetTargetProperty(postBodyGridOpacityAnimation, "Opacity");
        postBodyGridStoryboard.Children.Add(postBodyGridOpacityAnimation);

        collapsePostBodyButtonOpacityAnimation = new() {
            Duration = Utilities.Transitions.DefaultDuration,
            EasingFunction = postBodyGridEasingFunction,
            To = 0,
        };
        Storyboard.SetTarget(collapsePostBodyButtonOpacityAnimation, CollapsePostBodyButton);
        Storyboard.SetTargetProperty(collapsePostBodyButtonOpacityAnimation, "Opacity");
        postBodyGridStoryboard.Children.Add(collapsePostBodyButtonOpacityAnimation);

        postBodyGridStoryboard.Completed += PostBodyGridStoryboard_Completed;
    }
}
