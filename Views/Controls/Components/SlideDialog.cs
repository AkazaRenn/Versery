using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Shapes;

namespace Views.Controls.Components;

internal partial class SlideDialog: ContentDialog {
    public new UIElement? Content {
        get => container.Child;
        set => container.Child = value;
    }

    private readonly Popup popup = new() { IsOpen = false };
    private readonly Border container = new();
    private readonly TranslateTransform containerTranslateTransform = new();
    private readonly EasingFunctionBase easingFunction = new CubicEase();

    public SlideDialog() {
        Visibility = Visibility.Collapsed;
        container.RenderTransform = containerTranslateTransform;
        container.Loaded += Container_Loaded;
        popup.Child = container;
        base.Content = popup;
        Opened += ContentDialog_Opened;

        containerTranslationStoryboardAnimation = new() {
            Duration = Utilities.Transitions.DefaultDuration,
            EasingFunction = easingFunction,
        };
        transitionStoryboard.Children.Add(containerTranslationStoryboardAnimation);
        Storyboard.SetTarget(containerTranslationStoryboardAnimation, containerTranslateTransform);
        Storyboard.SetTargetProperty(containerTranslationStoryboardAnimation, "Y");

        smokeLayerOpacityStoryboardAnimation = new() {
            Duration = containerTranslationStoryboardAnimation.Duration,
            EasingFunction = easingFunction,
        };
        transitionStoryboard.Children.Add(smokeLayerOpacityStoryboardAnimation);
        Storyboard.SetTargetProperty(smokeLayerOpacityStoryboardAnimation, "Opacity");

        transitionStoryboard.Completed += TransitionStoryboard_Completed;
    }

    private void TransitionStoryboard_Completed(object? sender, object e) {
        container.IsHitTestVisible = true;
    }

    public async void HideGracefully() {
        var AnimationCompletedTask = new TaskCompletionSource();

        transitionStoryboard.Completed += (s, e) => {
            AnimationCompletedTask.SetResult();
        };

        AnimateTransition(false);
        await AnimationCompletedTask.Task;
        Hide();
    }

    public new void Hide() {
        base.Hide();
        popup.IsOpen = false;
    }

    private void ContentDialog_Opened(ContentDialog sender, ContentDialogOpenedEventArgs args) {
        // ContentDialog's smoke popup is the open root popup whose child is a bare Rectangle.
        var smokeLayer = VisualTreeHelper.GetOpenPopupsForXamlRoot(XamlRoot)
            .Select(p => p.Child)
            .OfType<Rectangle>()
            .FirstOrDefault();
        if (smokeLayer is not null) {
            smokeLayer.Opacity = 0;
            Storyboard.SetTarget(smokeLayerOpacityStoryboardAnimation, smokeLayer);
            smokeLayer.SizeChanged += SmokeLayer_SizeChanged;
        }

        container.Height = XamlRoot.Size.Height;
        container.Width = XamlRoot.Size.Width;
        popup.XamlRoot = XamlRoot;
        popup.IsOpen = true;
    }

    private void SmokeLayer_SizeChanged(object sender, SizeChangedEventArgs e) {
        container.Height = e.NewSize.Height;
        container.Width = e.NewSize.Width;
    }

    private void Container_Loaded(object sender, RoutedEventArgs e) {
        AnimateTransition(true);
    }

    private readonly Storyboard transitionStoryboard = new();
    private readonly DoubleAnimation containerTranslationStoryboardAnimation;
    private readonly DoubleAnimation smokeLayerOpacityStoryboardAnimation;
    private void AnimateTransition(bool enter) {
        transitionStoryboard.Stop();
        double distance = Content is FrameworkElement fe ? fe.ActualHeight + fe.Margin.Bottom : 0;

        if (enter) {
            easingFunction.EasingMode = EasingMode.EaseOut;

            containerTranslationStoryboardAnimation.From = distance;
            containerTranslationStoryboardAnimation.To = 0;

            smokeLayerOpacityStoryboardAnimation.From = 0;
            smokeLayerOpacityStoryboardAnimation.To = 1;
        } else {
            easingFunction.EasingMode = EasingMode.EaseIn;

            containerTranslationStoryboardAnimation.From = 0;
            containerTranslationStoryboardAnimation.To = distance;

            smokeLayerOpacityStoryboardAnimation.From = 1;
            smokeLayerOpacityStoryboardAnimation.To = 0;
        }

        container.IsHitTestVisible = false;
        transitionStoryboard.Begin();
    }
}