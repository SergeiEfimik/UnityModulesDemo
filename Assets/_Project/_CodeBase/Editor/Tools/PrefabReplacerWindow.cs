using System.Collections.Generic;
using System.Linq;
using sc.splines.spawner.runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace CodeBase.Editor.Tools
{
    public sealed class PrefabReplacerWindow : EditorWindow
    {
        private GameObject _oldPrefab;
        private GameObject _newPrefab;

        public static void ShowWindow()
        {
            GetWindow<PrefabReplacerWindow>("Prefab Replacer");
        }

        private void CreateGUI()
        {
            var header = new Label("Replace Prefab References in Scene")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginBottom = 8,
                },
            };

            rootVisualElement.Add(header);

            var oldPrefabField = new ObjectField("Old Prefab (To Find)")
            {
                objectType = typeof(GameObject),
                allowSceneObjects = false,
                value = _oldPrefab
            };

            oldPrefabField.RegisterValueChangedCallback(evt => _oldPrefab = (GameObject)evt.newValue);
            rootVisualElement.Add(oldPrefabField);

            var newPrefabField = new ObjectField("New Prefab (To Replace)")
            {
                objectType = typeof(GameObject),
                allowSceneObjects = false,
                value = _newPrefab
            };

            newPrefabField.RegisterValueChangedCallback(evt => _newPrefab = (GameObject)evt.newValue);
            rootVisualElement.Add(newPrefabField);

            var replaceButton = new Button(ExecuteReplacement)
            {
                text = "Find and Replace References",
                style =
                {
                    marginTop = 8,
                },
            };

            rootVisualElement.Add(replaceButton);
        }

        private void ExecuteReplacement()
        {
            if (!_oldPrefab || !_newPrefab)
            {
                EditorUtility.DisplayDialog(
                    "Error",
                    "Please assign both Old and New prefabs.",
                    "OK");
                return;
            }

            var activeScene = SceneManager.GetActiveScene();
            var rootObjects = activeScene.GetRootGameObjects();
            var spawnersToProcess = new List<SplineSpawner>();

            foreach (var rootObject in rootObjects)
            {
                var spawners = rootObject.GetComponentsInChildren<SplineSpawner>(true);

                if (spawners is not { Length: > 0 })
                    continue;

                foreach (var spawner in spawners)
                {
                    var spawnableObjects = spawner.inputObjects;

                    if (spawnableObjects != null && spawnableObjects.Count != 0 &&
                        spawnableObjects.Any(s => s.prefab == _oldPrefab))
                        spawnersToProcess.Add(spawner);
                }
            }

            int replaceCount = 0;

            foreach (var spawner in spawnersToProcess)
            {
                bool componentModified = false;

                foreach (var inputObject in spawner.inputObjects)
                {
                    if (inputObject.prefab != _oldPrefab)
                        continue;

                    inputObject.prefab = _newPrefab;
                    componentModified = true;
                    replaceCount++;
                }

                if (!componentModified)
                    continue;

                spawner.Respawn();
                EditorUtility.SetDirty(spawner);
            }

            if (replaceCount > 0)
            {
                EditorSceneManager.MarkSceneDirty(activeScene);
                EditorUtility.DisplayDialog(
                    "Success",
                    $"Successfully replaced {replaceCount} references across {spawnersToProcess.Count} components.",
                    "OK");
            }
            else
            {
                EditorUtility.DisplayDialog(
                    "Success",
                    $"Nothing to replace!",
                    "OK");
            }
        }
    }
}