using Microsoft.UI.Xaml;

namespace Views.Utilities;

internal static class Transitions {
    public static readonly ScalarTransition ScalarTransition = new();
    public static readonly TimeSpan DefaultDuration = ScalarTransition.Duration;
    public const double MaxTransitionDistance = 360;

    public static readonly Vector3Transition Vector3Transition = new() {
        Duration = DefaultDuration,
    };
}
