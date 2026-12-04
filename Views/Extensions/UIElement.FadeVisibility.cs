using CommunityToolkit.WinUI.Animations;
using DependencyPropertyGenerator;
using Microsoft.UI.Xaml;
using Views.Utilities;

namespace Views.Extensions;

[AttachedDependencyProperty<bool, DependencyObject>("FadeVisibility", DefaultValue = false)]
public static partial class UIElement {
    static partial void OnFadeVisibilityChanged(DependencyObject dependencyObject, bool oldValue, bool newValue) {
        if (oldValue == newValue) {
            return;
        }

        if (dependencyObject is not Microsoft.UI.Xaml.UIElement element) {
            return;
        }

        if (newValue) {
            // The toolkit requires separate animation instances per element.
            Implicit.SetShowAnimations(element, [
                new OpacityAnimation {
                    From = 0,
                    To = 1,
                    Duration = Transitions.DefaultDuration,
                },
            ]);
            Implicit.SetHideAnimations(element, [
                new OpacityAnimation {
                    From = 1,
                    To = 0,
                    Duration = Transitions.DefaultDuration,
                },
            ]);
        } else {
            element.ClearValue(Implicit.ShowAnimationsProperty);
            element.ClearValue(Implicit.HideAnimationsProperty);
        }
    }

    extension(Microsoft.UI.Xaml.UIElement uiElement) {
        public bool FadeVisibility {
            get => GetFadeVisibility(uiElement);
            set {
                // Workaround for controls in ListView not supporting implicit animations
                // https://github.com/microsoft/microsoft-ui-xaml/issues/6483
                if (value) {
                    uiElement.OpacityTransition = null;
                }
                SetFadeVisibility(uiElement, value);
                if (!value) {
                    uiElement.OpacityTransition = Utilities.Transitions.ScalarTransition;
                }
            }
        }
    }
}
