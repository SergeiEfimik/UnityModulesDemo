using System;
using UnityEditor;
using UnityEditor.Build;

namespace Modules.BuildPipeline.Editor.Extensions
{
    public static class BuildTargetExtension
    {
        public static NamedBuildTarget ToNamedBuildTarget(this BuildTarget target)
        {
            return target switch
            {
                BuildTarget.iOS => NamedBuildTarget.iOS,
                BuildTarget.Android => NamedBuildTarget.Android,
                BuildTarget.StandaloneWindows or
                    BuildTarget.StandaloneWindows64 or
                    BuildTarget.StandaloneOSX or
                    BuildTarget.StandaloneLinux64 =>
                    NamedBuildTarget.Standalone,
                _ => throw new ArgumentOutOfRangeException(nameof(target), target, null)
            };
        }
    }
}