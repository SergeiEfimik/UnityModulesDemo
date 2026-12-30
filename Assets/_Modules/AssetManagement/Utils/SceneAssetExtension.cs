#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Assemblies;

namespace Modules.AssetManagement.Utils
{
    public static class SceneAssetExtension
    {
        private const string SceneManagementAssemblyName = "Modules";
        private const string BaseSceneName = "BaseScene";

        private static readonly string[] TargetAssemblies =
        {
            SceneManagementAssemblyName,
            "CodeBase.Runtime",
        };

        private static readonly List<Type> CachedSceneTypes = new();

        public static bool TryGetSceneType(this SceneAsset asset, out Type sceneType)
        {
            if (CachedSceneTypes.Count == 0)
            {
                var allAssemblies = CurrentAssemblies.GetLoadedAssemblies();
                var sceneManagementAssembly =
                    allAssemblies.FirstOrDefault(a => a.GetName().Name == SceneManagementAssemblyName);

                if (sceneManagementAssembly == null)
                {
                    Debug.LogError($"Can't find assembly [{SceneManagementAssemblyName}]");
                    sceneType = null;
                    return false;
                }

                var baseScene = sceneManagementAssembly.GetTypes().FirstOrDefault(t => t.Name == BaseSceneName);

                if (baseScene == null)
                {
                    Debug.LogError(
                        $"Can't find type [{BaseSceneName}] in assembly [{SceneManagementAssemblyName}]");
                    sceneType = null;
                    return false;
                }

                foreach (string targetAssembly in TargetAssemblies)
                {
                    var assembly = allAssemblies.FirstOrDefault(a => a.GetName().Name == targetAssembly);

                    if (assembly == null)
                    {
                        Debug.LogError($"Can't find assembly [{targetAssembly}]");
                        continue;
                    }

                    foreach (var type in assembly.GetTypes())
                    {
                        if (type.IsClass && !type.IsAbstract && type.IsSubclassOf(baseScene))
                            CachedSceneTypes.Add(type);
                    }
                }
            }

            string sceneName = $"{asset.name}Scene";

            foreach (var type in CachedSceneTypes)
            {
                if (type.Name == sceneName)
                {
                    sceneType = type;
                    return true;
                }
            }

            sceneType = null;
            return false;
        }
    }
}
#endif