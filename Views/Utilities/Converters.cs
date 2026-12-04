using Microsoft.UI.Xaml;
using Views.Strings;

namespace Views.Utilities;

internal static class Converters {
    public static bool Reverse(bool value) => !value;
    public static bool IsNull(object? value) => value is null;
    public static bool IsNotNull(object? value) => value is not null;
    public static bool StringIsNotNullOrEmpty(string? value) => !string.IsNullOrEmpty(value);
    public static bool StringIsNotNullOrWhiteSpace(string? value) => !string.IsNullOrWhiteSpace(value);
    public static Visibility BoolToVisibility(bool value) => value ? Visibility.Visible : Visibility.Collapsed;
    public static Visibility BoolToVisibilityReversed(bool value) => BoolToVisibility(!value);
    public static Visibility NullableObjectToVisibility(object? value) => BoolToVisibility(IsNotNull(value));
    public static double Select(bool selector, double falseValue, double trueValue) => selector ? trueValue : falseValue;
    public static bool Equals(int left, int right) => left == right;
    public new static bool Equals(object? left, object? right) => left == right;
    public static bool IsGreaterThan(int value, int max) => value > max;
    public static string RelativeStringShort(System.DateTimeOffset dateTime) => dateTime.RelativeStringShort;
}
