using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Modules.Tools.Editor
{
    [InitializeOnLoad]
    public static class PlayModeStateListener
    {
        private const string Bootstrap = nameof(Bootstrap);

        static PlayModeStateListener()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (EditorPrefs.GetBool(PrefsConstant.DisableStartFromBootstrap))
                return;

            if (state != PlayModeStateChange.EnteredPlayMode)
                return;

            if (SceneManager.GetActiveScene().name != Bootstrap)
                LoadBootstrapScene();
        }

        private static void LoadBootstrapScene()
        {
            Debug.LogWarning("Auto load Bootstrap scene");
            SceneManager.LoadScene(Bootstrap);
        }
    }
}