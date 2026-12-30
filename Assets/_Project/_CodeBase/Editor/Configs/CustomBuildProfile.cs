using Sirenix.OdinInspector;
using UnityEngine;

namespace CodeBase.Editor.Configs
{
    [CreateAssetMenu(menuName = nameof(ProjectConfig) + "/" + nameof(CustomBuildProfile),
        fileName = nameof(CustomBuildProfile))]
    public sealed class CustomBuildProfile : ScriptableObject
    {
        [SerializeField] private BuildType _buildType;
        [SerializeField] private Platform _platform;

        [ShowIf("IsAndroid")]
        [SerializeField] private AndroidBundle _androidBundle;

        [ShowIf("IsAndroid")]
        [SerializeField] private bool _symbols;

        [ShowIf("IsAndroid")]
        // ReSharper disable once InconsistentNaming
        [SerializeField] private bool _ARMv7;

        [ShowIf("IsAndroid")]
        [SerializeField] private bool _buildAndRun;

        [SerializeField] private bool _debug;

        [ShowIf("IsProd")]
        [SerializeField] private bool _logs;

        [ShowIf("IsProd")]
        [SerializeField] private bool _cheats;

        public string BuildTarget => _platform.ToString();
        public bool IsProd => _buildType == BuildType.Prod;
        public bool IsAPK => IsAndroid && _androidBundle == AndroidBundle.APK;
        public bool IsSymbolsChecked => IsAndroid && _symbols;
        public bool IsARMv7Checked => IsAndroid && _ARMv7;
        public bool IsBuildAndRunChecked => IsAndroid && _buildAndRun;
        public bool IsDebug => _debug;
        public bool IsLogsEnabled => _logs;
        public bool IsCheatsEnabled => _cheats;

        private bool IsAndroid => _platform == Platform.Android;

        private enum BuildType
        {
            Dev = 0,
            Prod = 1
        }

        private enum Platform
        {
            Android = 0,
            // ReSharper disable once InconsistentNaming
            [InspectorName("iOS")] iOS = 1
        }

        private enum AndroidBundle
        {
            AAB = 0,
            APK = 1
        }
    }
}