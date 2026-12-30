using System;
using System.Runtime.CompilerServices;
using Unity.Scripting.LifecycleManagement;

namespace Modules.Native
{
    [AutoStaticsCleanup]
    public static partial class ApplicationInfo
    {
        private static ApplicationPlatform _platform = ApplicationPlatform.Unknown;

        [OnCodeLoaded]
        private static void Initialize()
        {
            Provider =
#if UNITY_EDITOR
                Platform.IsEditor()
                    ? new EditorApplicationInfoProvider()
                    :
#endif
                    Platform switch
                    {
                        ApplicationPlatform.Android => new AndroidApplicationInfoProvider(),
                        ApplicationPlatform.iOS => new IOSApplicationInfoProvider(),
                        _ => null
                    };
        }

        public static bool IsEditorOrDev
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get =>
#if UNITY_EDITOR || DEV_BUILD
                true;
#else
                false;
#endif
        }

        public static bool IsLogsEnabled
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return IsEditorOrDev ||
#if LOGS_ENABLED
                       true;
#else
                       false;
#endif
            }
        }

        public static bool IsCheatsEnabled
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get
            {
                return IsEditorOrDev ||
#if CHEATS_ENABLED
                       true;
#else
                       false;
#endif
            }
        }

        public static bool IsProdBuild
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => !IsEditorOrDev;
        }

        public static ApplicationPlatform Platform
        {
            get
            {
                if (_platform == ApplicationPlatform.Unknown)
                    _platform = GetCurrentPlatform();

                return _platform;
            }
        }

        public static IApplicationInfoProvider Provider { get; private set; }

        private static ApplicationPlatform GetCurrentPlatform()
        {
            var platform = ApplicationPlatform.
#if UNITY_EDITOR
                Editor;
#else
                Unknown;
#endif

            platform |= ApplicationPlatform.
#if UNITY_STANDALONE
                Desktop;
#elif UNITY_ANDROID
                Android;
#elif UNITY_IOS
                iOS;
#elif UNITY_WEBGL
                WebGL;
#else
                Unknown;
#endif
            return platform == ApplicationPlatform.Unknown
                ? throw new ApplicationException("Unsupported application platform!")
                : platform;
        }
    }
}