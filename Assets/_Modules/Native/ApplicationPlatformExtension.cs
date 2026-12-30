namespace Modules.Native
{
    public static class ApplicationPlatformExtension
    {
        public static bool IsEditor(this ApplicationPlatform platform) =>
            (platform & ApplicationPlatform.Editor) != ApplicationPlatform.Unknown;

        public static bool IsDesktop(this ApplicationPlatform platform) =>
            platform == ApplicationPlatform.Desktop;

        public static bool IsEditorOrDesktop(this ApplicationPlatform platform) =>
            (platform & (ApplicationPlatform.Editor | ApplicationPlatform.Desktop)) !=
            ApplicationPlatform.Unknown;

        public static bool IsMobile(this ApplicationPlatform platform) =>
            platform is ApplicationPlatform.Android or ApplicationPlatform.iOS;

        public static bool IsAndroid(this ApplicationPlatform platform) =>
            platform == ApplicationPlatform.Android;

        public static bool IsEditorOrAndroid(this ApplicationPlatform platform) =>
            (platform & (ApplicationPlatform.Editor | ApplicationPlatform.Android)) !=
            ApplicationPlatform.Unknown;

        public static bool IsIOS(this ApplicationPlatform platform) =>
            platform == ApplicationPlatform.iOS;

        public static bool IsEditorOrIOS(this ApplicationPlatform platform) =>
            (platform & (ApplicationPlatform.Editor | ApplicationPlatform.iOS)) !=
            ApplicationPlatform.Unknown;
    }
}