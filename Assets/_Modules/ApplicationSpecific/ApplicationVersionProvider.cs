using System;
using Modules.Native;
using Modules.Tools.Debug;
using UnityEngine;

namespace Modules.ApplicationSpecific
{
    public sealed class ApplicationVersionProvider
    {
        public const string GitHashFileName = "GitCommitHash";

        public string GetVersion()
        {
            if (ApplicationInfo.IsProdBuild || ApplicationInfo.Platform.IsAndroid())
                return Application.version;

            string version = $"{Application.version}_test";

            try
            {
                var hash = Resources.Load<TextAsset>(GitHashFileName);
                version += $"_{hash.text}";
            }
            catch (Exception e)
            {
                this.LogError($"Error getting commit hash: {e}");
            }

            return version;
        }
    }
}