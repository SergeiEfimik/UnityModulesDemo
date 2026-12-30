using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace CodeBase.Editor.Tools
{
    public sealed class YPositionChecker : EditorWindow
    {
        private readonly List<Transform> _results = new();
        private Transform _target;
        private bool _hasScanned;
        private ObjectField _targetField;
        private Button _checkButton;
        private VisualElement _resultsContainer;

        public static void Check()
        {
            var window = GetWindow<YPositionChecker>("Y Position Checker");
            window._target = Selection.activeTransform;
            window._results.Clear();
            window._hasScanned = false;
            window.RefreshTargetField();
            window.RefreshCheckButton();
            window.RefreshResults();
        }

        private void CreateGUI()
        {
            _targetField = new ObjectField("Root Transform")
            {
                objectType = typeof(Transform),
                allowSceneObjects = true,
                value = _target
            };

            _targetField.RegisterValueChangedCallback(evt =>
            {
                _target = (Transform)evt.newValue;
                _results.Clear();
                _hasScanned = false;
                RefreshCheckButton();
                RefreshResults();
            });

            rootVisualElement.Add(_targetField);

            _checkButton = new Button(() =>
            {
                FindChildrenWithNonzeroLocalY();
                RefreshResults();
            })
            {
                text = "Check Direct Children"
            };

            rootVisualElement.Add(_checkButton);
            RefreshCheckButton();

            _resultsContainer = new VisualElement();
            _resultsContainer.style.flexGrow = 1;
            rootVisualElement.Add(_resultsContainer);
            RefreshResults();
        }

        private void RefreshTargetField()
        {
            _targetField?.SetValueWithoutNotify(_target);
        }

        private void RefreshCheckButton()
        {
            _checkButton?.SetEnabled(_target);
        }

        private void RefreshResults()
        {
            if (_resultsContainer == null)
                return;

            _resultsContainer.Clear();

            if (!_hasScanned)
                return;

            if (_results.Count == 0)
            {
                _resultsContainer.Add(new Label("No direct children have a nonzero local Y position."));
                return;
            }

            var resultsLabel = new Label($"Found {_results.Count} object(s):");
            resultsLabel.style.unityFontStyleAndWeight = FontStyle.Bold;
            resultsLabel.style.marginTop = 8;
            _resultsContainer.Add(resultsLabel);

            var resultsScrollView = new ScrollView();
            resultsScrollView.style.flexGrow = 1;
            _resultsContainer.Add(resultsScrollView);

            foreach (var result in _results)
            {
                if (!result)
                    continue;

                var resultButton = new Button(() =>
                {
                    Selection.activeTransform = result;
                    EditorGUIUtility.PingObject(result.gameObject);
                })
                {
                    text = $"{result.name} (Local Y: {result.localPosition.y})"
                };

                resultsScrollView.Add(resultButton);
            }
        }

        private void FindChildrenWithNonzeroLocalY()
        {
            _results.Clear();

            for (int i = 0; i < _target.childCount; i++)
            {
                var child = _target.GetChild(i);

                if (child.localPosition.y != 0f)
                    _results.Add(child);
            }

            _hasScanned = true;
        }
    }
}