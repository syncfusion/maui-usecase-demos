namespace DepositConnect.Services;

/// <summary>
/// Reads the operating system's reduce-motion preference (R8.4, R10.8).
/// Android: animator duration scale is 0. Windows: animations are off. iOS and Mac Catalyst: Reduce Motion is on.
/// </summary>
public static class OsMotionPreference
{
    public static bool IsReduced()
    {
#if ANDROID
        var resolver = Android.App.Application.Context.ContentResolver;
        return Android.Provider.Settings.Global.GetFloat(resolver, Android.Provider.Settings.Global.AnimatorDurationScale, 1f) == 0f;
#elif WINDOWS
        return !new global::Windows.UI.ViewManagement.UISettings().AnimationsEnabled;
#elif IOS || MACCATALYST
        return UIKit.UIAccessibility.IsReduceMotionEnabled;
#else
        return false;
#endif
    }
}
