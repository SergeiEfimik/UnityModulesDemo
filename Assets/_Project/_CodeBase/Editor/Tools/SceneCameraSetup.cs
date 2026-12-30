using UnityEditor;
using UnityEngine;

namespace CodeBase.Editor.Tools
{
    public static class SceneCameraSetup
    {
        public static void SetRotation()
        {
            var view = SceneView.lastActiveSceneView;

            // Fallback: if no scene view was focused, grab the first one available
            if (!view && SceneView.sceneViews.Count > 0)
                view = SceneView.sceneViews[0] as SceneView;

            if (!view)
            {
                Debug.LogWarning("Set Scene Camera Rotation: no Scene View is open.");
                return;
            }

            view.rotation = Quaternion.Euler(55f, 0f, 0f);
            view.orthographic = true;
            view.Repaint();
        }

        public static bool Validate()
        {
            return SceneView.lastActiveSceneView || SceneView.sceneViews.Count > 0;
        }
    }
}