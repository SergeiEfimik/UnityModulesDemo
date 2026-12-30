using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace CodeBase.Editor.Tools.SpriteOverlap
{
    public sealed class SpriteOverlapDetectorWindow : EditorWindow
    {
        private const string HiddenParentName = "_Hidden Object Parent";
        private const string ObjectsChildName = "_Objects";
        private const string UndoName = "Reparent Hidden Sprites";
        private const float MinimumOverlapPercentage = 0.40f;

        private readonly List<OverlapResult> _results = new();
        private readonly List<OverlapResult> _natureResults = new();
        private readonly List<OverlapResult> _objectResults = new();

        private GameObject _sourceParent;
        private float _natureOverlapThreshold = 0.9f;
        private float _objectsOverlapThreshold = 0.7f;
        private float _alphaCutoff = 0.1f;
        private int _sampleResolution = 128;

        private string _statusMessage = "";
        private ObjectField _sourceParentField;
        private HelpBox _statusHelpBox;
        private VisualElement _resultsContainer;

        public static void ShowWindow()
        {
            GetWindow<SpriteOverlapDetectorWindow>("Sprite Overlap Detector");
        }

        private void CreateGUI()
        {
            var header = new Label("Sprite Overlap Detector")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginBottom = 4,
                },
            };
            rootVisualElement.Add(header);

            rootVisualElement.Add(new HelpBox(
                "Detects SpriteRenderer objects that are visually hidden by other sprites.\n" +
                "Uses pixel-level analysis from the game map camera's perspective.\n" +
                "Automatically reparents hidden objects under 'Hidden Object Parent'.",
                HelpBoxMessageType.Info));

            _sourceParentField = new ObjectField("Source Parent")
            {
                objectType = typeof(GameObject),
                allowSceneObjects = true,
                value = _sourceParent
            };
            _sourceParentField.RegisterValueChangedCallback(evt => _sourceParent = (GameObject)evt.newValue);
            rootVisualElement.Add(_sourceParentField);

            var settingsTitle = new Label("Settings")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginTop = 8,
                },
            };
            rootVisualElement.Add(settingsTitle);

            var natureThresholdSlider = new Slider("Nature Overlap (%)", 0, 100)
            {
                showInputField = true,
                value = _natureOverlapThreshold * 100
            };

            natureThresholdSlider.RegisterValueChangedCallback(evt =>
            {
                _natureOverlapThreshold = evt.newValue / 100f;
                RefreshResults();
            });

            rootVisualElement.Add(natureThresholdSlider);

            var objectsThresholdSlider = new Slider("Objects Overlap (%)", 0, 100)
            {
                showInputField = true,
                value = _objectsOverlapThreshold * 100
            };

            objectsThresholdSlider.RegisterValueChangedCallback(evt =>
            {
                _objectsOverlapThreshold = evt.newValue / 100f;
                RefreshResults();
            });

            rootVisualElement.Add(objectsThresholdSlider);

            var alphaCutoffSlider = new Slider("Alpha Cutoff", 0.01f, 1f)
            {
                showInputField = true,
                value = _alphaCutoff,
                tooltip = "Alpha cutoff threshold for determining if a pixel is considered opaque."
            };

            alphaCutoffSlider.RegisterValueChangedCallback(evt => _alphaCutoff = evt.newValue);
            rootVisualElement.Add(alphaCutoffSlider);

            var sampleResolutionSlider = new SliderInt("Sample Resolution", 32, 512)
            {
                showInputField = true,
                value = _sampleResolution,
                tooltip =
                    "Resolution of the sample grid used for pixel-level analysis. Higher is more accurate, but slower."
            };

            sampleResolutionSlider.RegisterValueChangedCallback(evt => _sampleResolution = evt.newValue);
            rootVisualElement.Add(sampleResolutionSlider);

            var actions = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                },
            };

            var detectButton = new Button(() =>
            {
                DetectAndReparent();
                RefreshStatus();
                RefreshResults();
            })
            {
                text = "Detect & Reparent Hidden",
                style =
                {
                    flexGrow = 1,
                },
            };

            actions.Add(detectButton);

            var clearButton = new Button(() =>
            {
                _results.Clear();
                _statusMessage = "";
                RefreshStatus();
                RefreshResults();
                Repaint();
            })
            {
                text = "Clear",
                style =
                {
                    width = 80,
                },
            };

            actions.Add(clearButton);
            rootVisualElement.Add(actions);
            rootVisualElement.Add(new HelpBox("Clear: Resets analysis results and status message.",
                HelpBoxMessageType.None));

            _statusHelpBox = new HelpBox("", HelpBoxMessageType.None);
            rootVisualElement.Add(_statusHelpBox);
            _resultsContainer = new VisualElement();
            rootVisualElement.Add(_resultsContainer);
            RefreshStatus();
            RefreshResults();
        }

        private void DetectAndReparent()
        {
            if (!_sourceParent)
            {
                EditorUtility.DisplayDialog("Error", "Please assign a Source Parent.", "OK");
                return;
            }

            if (PrefabUtility.IsPartOfPrefabInstance(_sourceParent))
            {
                EditorUtility.DisplayDialog(
                    "Error",
                    $"'{_sourceParent.name}' is a prefab instance, its children can't be reparented.\n" +
                    "Open it in Prefab Mode (in context) and assign its root from the Hierarchy.",
                    "OK");
                return;
            }

            var mapCamera = FindMapCamera();

            if (!mapCamera)
            {
                EditorUtility.DisplayDialog(
                    "Error",
                    "No camera found in the current scene.\n" +
                    "Ensure your game map scene has a camera tagged as 'MainCamera'.",
                    "OK");
                return;
            }

            _results.Clear();

            var targets = CollectTargets(_sourceParent);

            if (targets.Count == 0)
            {
                _statusMessage = "No SpriteRenderers found in source parent.";
                Repaint();
                return;
            }

            bool cancelled = AnalyzeTargets(mapCamera, targets);

            _results.Sort((a, b) => b.OverlapPercentage.CompareTo(a.OverlapPercentage));

            if (cancelled)
            {
                _statusMessage = "Analysis cancelled. Nothing was reparented.";
                Repaint();
                return;
            }

            var objectsToReparent = CollectObjectsToReparent();

            int reparented = 0;

            if (objectsToReparent.Count > 0)
            {
                Undo.IncrementCurrentGroup();
                int undoGroup = Undo.GetCurrentGroup();
                Undo.SetCurrentGroupName(UndoName);

                var hiddenParent = FindOrCreateHiddenParent(_sourceParent);

                foreach (var transform in objectsToReparent)
                {
                    Undo.SetTransformParent(transform, hiddenParent.transform, UndoName);
                    reparented++;
                }

                Undo.CollapseUndoOperations(undoGroup);
            }

            int natureHidden = _results.Count(r => !r.IsObject && r.OverlapPercentage >= _natureOverlapThreshold);
            int objectsHidden = _results.Count(r => r.IsObject && r.OverlapPercentage >= _objectsOverlapThreshold);
            _statusMessage =
                $"Analysis complete. " +
                $"Found {natureHidden} hidden nature objects (≥{_natureOverlapThreshold:P0}) " +
                $"and {objectsHidden} hidden objects (≥{_objectsOverlapThreshold:P0}) out of {_results.Count}.\n" +
                $"Reparented {reparented} objects to '{HiddenParentName}'.";

            Repaint();
        }

        private bool AnalyzeTargets(Camera mapCamera, List<TargetInfo> targets)
        {
            var sceneRenderers = CollectSceneRenderers(_sourceParent);
            var resultIndexByObject = new Dictionary<GameObject, int>();
            bool cancelled = false;

            try
            {
                using var analyzer = new SpriteOverlapAnalyzer(
                    mapCamera, sceneRenderers, _sampleResolution, _alphaCutoff);

                for (int i = 0; i < targets.Count; i++)
                {
                    var target = targets[i];

                    if (EditorUtility.DisplayCancelableProgressBar(
                            "Detecting Overlaps",
                            $"Checking {target.Owner.name}... ({i + 1}/{targets.Count})",
                            (float)i / targets.Count))
                    {
                        cancelled = true;
                        break;
                    }

                    var analysis = analyzer.Analyze(target.Renderer, target.Owner.transform);

                    if (analysis.OverlapPercentage <= MinimumOverlapPercentage)
                        continue;

                    ImmutableArray<ObjectOccluderInfo> objectOccluders = new();

                    if (target.IsObject)
                    {
                        objectOccluders = analyzer.AnalyzeObject(target.Renderer, target.Owner.transform);
                    }

                    var result = new OverlapResult
                    (
                        target.Owner,
                        analysis.OverlapPercentage,
                        analysis.PrimaryOccluder,
                        target.IsObject,
                        objectOccluders
                    );

                    // Object with several sprites - keep the highest overlap percentage
                    if (resultIndexByObject.TryGetValue(target.Owner, out int index))
                    {
                        if (result.OverlapPercentage > _results[index].OverlapPercentage)
                            _results[index] = result;
                    }
                    else
                    {
                        resultIndexByObject[target.Owner] = _results.Count;
                        _results.Add(result);
                    }
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            return cancelled;
        }

        private List<Transform> CollectObjectsToReparent()
        {
            // Determine which objects to reparent based on nature vs other object logic
            var objectsToReparent = new List<Transform>();
            var reparentedSet = new HashSet<GameObject>();
            Transform objectsFolder = _sourceParent.transform.Find(ObjectsChildName);

            foreach (var result in _results)
            {
                float threshold = result.IsObject ? _objectsOverlapThreshold : _natureOverlapThreshold;

                if (!result.GameObject || result.OverlapPercentage < threshold)
                    continue;

                if (result.IsObject)
                {
                    // Object is hidden - reparent nature occluders whose own area exceeds threshold over the object
                    if (result.ObjectOccluders == null)
                        continue;

                    foreach (var bo in result.ObjectOccluders)
                    {
                        if (!bo.Occluder || IsInObjectsFolder(bo.Occluder, objectsFolder) ||
                            reparentedSet.Contains(bo.Occluder) ||
                            bo.OccluderCoverPercentage < _objectsOverlapThreshold)
                            continue;

                        objectsToReparent.Add(bo.Occluder.transform);
                        reparentedSet.Add(bo.Occluder);
                    }
                }
                else
                {
                    // Nature object is hidden - reparent it as usual
                    if (IsInObjectsFolder(result.GameObject, objectsFolder) ||
                        reparentedSet.Contains(result.GameObject))
                        continue;

                    objectsToReparent.Add(result.GameObject.transform);
                    reparentedSet.Add(result.GameObject);
                }
            }

            return objectsToReparent;
        }

        private void RefreshStatus()
        {
            if (_statusHelpBox == null)
                return;

            _statusHelpBox.text = _statusMessage;
            _statusHelpBox.style.display = string.IsNullOrEmpty(_statusMessage)
                ? DisplayStyle.None
                : DisplayStyle.Flex;
        }

        private void RefreshResults()
        {
            if (_resultsContainer == null)
                return;

            _resultsContainer.Clear();

            _natureResults.Clear();
            _objectResults.Clear();
            int natureHidden = 0;
            int objectsHidden = 0;

            foreach (var result in _results)
            {
                if (result.IsObject)
                {
                    _objectResults.Add(result);

                    if (result.OverlapPercentage >= _objectsOverlapThreshold)
                        objectsHidden++;
                }
                else
                {
                    _natureResults.Add(result);

                    if (result.OverlapPercentage >= _natureOverlapThreshold)
                        natureHidden++;
                }
            }

            if (_results.Count == 0)
                return;

            var resultsTitle = new Label("Results")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginTop = 8,
                },
            };

            _resultsContainer.Add(resultsTitle);

            var columns = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                },
            };

            columns.Add(CreateResultsColumn("Nature", _natureResults));
            columns.Add(CreateResultsColumn("Objects", _objectResults));
            _resultsContainer.Add(columns);
            _resultsContainer.Add(new Label(
                $"Hidden nature (≥{_natureOverlapThreshold:P0}): {natureHidden} | " +
                $"Hidden objects (≥{_objectsOverlapThreshold:P0}): {objectsHidden} | Total: {_results.Count}"));
        }

        private VisualElement CreateResultsColumn(string header, List<OverlapResult> results)
        {
            var column = new VisualElement
            {
                style =
                {
                    flexGrow = 1,
                },
            };

            var columnHeader = new Label(header)
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                },
            };

            column.Add(columnHeader);

            var listView = new ListView(results, 22f, CreateResultRow,
                (element, index) => { BindResultRow(element, results[index]); })
            {
                selectionType = SelectionType.None,
                virtualizationMethod = CollectionVirtualizationMethod.FixedHeight,
                fixedItemHeight = 22f,
                style =
                {
                    height = Mathf.Min(300f, Mathf.Max(22f, results.Count * 22f)),
                },
            };
            column.Add(listView);

            return column;
        }

        private static VisualElement CreateResultRow()
        {
            var row = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    height = 22,
                },
            };

            row.Add(new ObjectField
            {
                objectType = typeof(GameObject),
                allowSceneObjects = true,
                style =
                {
                    flexGrow = 1,
                },
            });
            row.Add(new Label
            {
                style =
                {
                    width = 60,
                },
            });

            return row;
        }

        private static void BindResultRow(VisualElement row, OverlapResult result)
        {
            ((ObjectField)row[0]).value = result.GameObject;
            ((Label)row[1]).text = result.OverlapPercentage.ToString("P1", CultureInfo.InvariantCulture);
        }

        private static List<TargetInfo> CollectTargets(GameObject sourceParent)
        {
            var targets = new List<TargetInfo>();
            var parent = sourceParent.transform;
            Transform objectsFolder = null;

            for (int i = 0; i < parent.childCount; i++)
            {
                var child = parent.GetChild(i);

                switch (child.name)
                {
                    case HiddenParentName: continue;
                    case ObjectsChildName:
                        objectsFolder = child;
                        continue;
                    default: CollectFromChild(child, parent, false, targets); break;
                }
            }

            if (objectsFolder)
                CollectFromChild(objectsFolder, parent, true, targets);

            return targets;
        }

        private static void CollectFromChild(
            Transform child,
            Transform sourceParent,
            bool isObject,
            List<TargetInfo> targets)
        {
            foreach (var renderer in child.GetComponentsInChildren<SpriteRenderer>(false))
            {
                if (renderer.enabled && renderer.sprite)
                    targets.Add(new TargetInfo(renderer, GetOwner(renderer, sourceParent), isObject));
            }
        }

        /// <summary>
        /// Object to reparent: the nature prefab instance root (children of prefab instances can't be reparented).
        /// </summary>
        private static GameObject GetOwner(SpriteRenderer renderer, Transform sourceParent)
        {
            var root = PrefabUtility.GetOutermostPrefabInstanceRoot(renderer.gameObject);

            if (root && root.transform != sourceParent && root.transform.IsChildOf(sourceParent))
                return root;

            return renderer.gameObject;
        }

        private static bool IsInObjectsFolder(GameObject candidate, Transform objectsFolder)
        {
            return candidate && objectsFolder &&
                   (candidate.transform == objectsFolder || candidate.transform.IsChildOf(objectsFolder));
        }

        private static List<SpriteRenderer> CollectSceneRenderers(GameObject sourceParent)
        {
            var renderers = new HashSet<SpriteRenderer>(
                FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Exclude));

            renderers.UnionWith(sourceParent.GetComponentsInChildren<SpriteRenderer>(false));

            // In Prefab Mode (in context) the original instance still exists in the main scene - skip duplicates
            var prefabStage = PrefabStageUtility.GetCurrentPrefabStage();
            var editedInstance = prefabStage?.openedFromInstanceRoot;

            if (editedInstance)
                renderers.RemoveWhere(r => r.transform.IsChildOf(editedInstance.transform));

            return renderers.ToList();
        }

        private static Camera FindMapCamera()
        {
            var cameras = FindObjectsByType<Camera>(FindObjectsInactive.Exclude);

            foreach (var camera in cameras)
            {
                if (camera.CompareTag("MainCamera"))
                    return camera;
            }

            foreach (var camera in cameras)
            {
                if (camera.name.Contains("Camera"))
                    return camera;
            }

            return cameras.Length > 0 ? cameras[0] : null;
        }

        private static GameObject FindOrCreateHiddenParent(GameObject sourceParent)
        {
            for (int i = 0; i < sourceParent.transform.childCount; i++)
            {
                var child = sourceParent.transform.GetChild(i);

                if (child.name == HiddenParentName)
                    return child.gameObject;
            }

            var hiddenParent = new GameObject(HiddenParentName);
            Undo.RegisterCreatedObjectUndo(hiddenParent, UndoName);
            Undo.SetTransformParent(hiddenParent.transform, sourceParent.transform, UndoName);
            hiddenParent.transform.SetSiblingIndex(0);

            return hiddenParent;
        }

        private struct OverlapResult
        {
            public readonly GameObject GameObject;
            public readonly float OverlapPercentage;
            public readonly GameObject Occluder;
            public readonly bool IsObject;
            public readonly ImmutableArray<ObjectOccluderInfo> ObjectOccluders;

            public OverlapResult(
                GameObject gameObject,
                float overlapPercentage,
                GameObject occluder,
                bool isObject,
                ImmutableArray<ObjectOccluderInfo> objectOccluders)
            {
                GameObject = gameObject;
                OverlapPercentage = overlapPercentage;
                Occluder = occluder;
                IsObject = isObject;
                ObjectOccluders = objectOccluders;
            }
        }

        private struct TargetInfo
        {
            public readonly SpriteRenderer Renderer;
            public readonly GameObject Owner;
            public readonly bool IsObject;

            public TargetInfo(SpriteRenderer renderer, GameObject owner, bool isObject)
            {
                Renderer = renderer;
                Owner = owner;
                IsObject = isObject;
            }
        }
    }
}