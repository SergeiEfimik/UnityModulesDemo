using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace CodeBase.Editor.Tools
{
    public sealed class PngCanvasChanger : EditorWindow
    {
        [SerializeField] private List<Object> _images = new();
        [SerializeField] private int _leftMargin = 16;
        [SerializeField] private int _topMargin = 4;
        [SerializeField] private int _rightMargin = 16;
        [SerializeField] private int _bottomMargin = 2;

        private string _statusMessage;
        private Label _imagesCountLabel;
        private ScrollView _imagesScrollView;
        private Button _clearButton;
        private readonly List<Button> _operationButtons = new();
        private Label _statusLabel;

        public static void Open()
        {
            var window = GetWindow<PngCanvasChanger>("Change PNG Canvas");
            window.minSize = new Vector2(400, 520);
            var windowPosition = window.position;

            if (windowPosition.height < window.minSize.y)
            {
                windowPosition.height = window.minSize.y;
                window.position = windowPosition;
            }

            window.SetImages(Selection.objects);
            window.Show();
        }

        [MenuItem("Assets/Change PNG canvas", true)]
        private static bool ValidateChangePngCanvas()
        {
            return Selection.objects.Any(IsPng);
        }

        [MenuItem("Assets/Change PNG canvas", false, 2000)]
        private static void ChangeSelectedPngs()
        {
            Open();
        }

        private void CreateGUI()
        {
            _operationButtons.Clear();

            var header = new Label("PNG Canvas Changer")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                },
            };

            rootVisualElement.Add(header);

            var description = new Label(
                "Remove Empty Spaces crops transparent borders. Set Space replaces the margins around " +
                "visible pixels. Expand Space adds padding to each image's existing canvas.")
            {
                style =
                {
                    whiteSpace = WhiteSpace.Normal,
                    marginTop = 4,
                    marginBottom = 8,
                },
            };

            rootVisualElement.Add(description);

            var imageHeader = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center,
                },
            };

            _imagesCountLabel = new Label
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    flexGrow = 1,
                },
            };

            imageHeader.Add(_imagesCountLabel);

            var addSelectedButton = new Button(() =>
            {
                AddSelectedImages(Selection.objects);
                RefreshImageList();
                RefreshStatus();
            })
            {
                text = "Add Selected"
            };

            imageHeader.Add(addSelectedButton);

            _clearButton = new Button(() =>
            {
                _images.Clear();
                RefreshImageList();
            })
            {
                text = "Clear"
            };

            imageHeader.Add(_clearButton);
            rootVisualElement.Add(imageHeader);

            _imagesScrollView = new ScrollView
            {
                style =
                {
                    flexGrow = 1,
                    minHeight = 320,
                },
            };

            rootVisualElement.Add(_imagesScrollView);

            RefreshImageList();

            var marginsTitle = new Label("Margins (pixels)")
            {
                style =
                {
                    unityFontStyleAndWeight = FontStyle.Bold,
                    marginTop = 8,
                },
            };

            rootVisualElement.Add(marginsTitle);

            var horizontalMargins = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                },
            };

            horizontalMargins.Add(CreateMarginField("Left", _leftMargin, value => _leftMargin = value));
            horizontalMargins.Add(CreateMarginField("Top", _topMargin, value => _topMargin = value));
            rootVisualElement.Add(horizontalMargins);

            var verticalMargins = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                },
            };

            verticalMargins.Add(CreateMarginField("Right", _rightMargin, value => _rightMargin = value));
            verticalMargins.Add(CreateMarginField("Bottom", _bottomMargin, value => _bottomMargin = value));
            rootVisualElement.Add(verticalMargins);

            var operations = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                },
            };

            AddOperationButton(operations, "Remove Empty Spaces", CanvasOperation.RemoveEmptySpaces);
            AddOperationButton(operations, "Set Space", CanvasOperation.SetSpace);
            AddOperationButton(operations, "Expand Space", CanvasOperation.ExpandSpace);
            rootVisualElement.Add(operations);

            _statusLabel = new Label
            {
                style =
                {
                    whiteSpace = WhiteSpace.Normal,
                    marginTop = 8,
                },
            };

            rootVisualElement.Add(_statusLabel);
            RefreshStatus();
        }

        private void AddOperationButton(VisualElement parent, string label, CanvasOperation operation)
        {
            var button = new Button(() =>
            {
                ApplyOperation(operation);
                RefreshStatus();
            })
            {
                text = label,
                style =
                {
                    flexGrow = 1,
                },
            };

            _operationButtons.Add(button);
            parent.Add(button);
        }

        private IntegerField CreateMarginField(string label, int value, Action<int> setValue)
        {
            var field = new IntegerField(label)
            {
                value = value,
                style =
                {
                    flexGrow = 1,
                },
            };

            field.RegisterValueChangedCallback(evt =>
            {
                int margin = Mathf.Max(0, evt.newValue);
                setValue(margin);

                if (margin != evt.newValue)
                    field.SetValueWithoutNotify(margin);
            });

            return field;
        }

        private void RefreshImageList()
        {
            if (_imagesCountLabel == null || _imagesScrollView == null)
                return;

            _imagesCountLabel.text = $"Images ({_images.Count})";
            _imagesScrollView.Clear();

            for (int i = 0; i < _images.Count; i++)
            {
                int imageIndex = i;

                var row = new VisualElement
                {
                    style =
                    {
                        flexDirection = FlexDirection.Row,
                    },
                };

                var imageField = new ObjectField
                {
                    objectType = typeof(Object),
                    allowSceneObjects = false,
                    value = _images[imageIndex],
                    style =
                    {
                        flexGrow = 1,
                    },
                };

                imageField.RegisterValueChangedCallback(evt => _images[imageIndex] = evt.newValue);
                row.Add(imageField);

                var removeButton = new Button(() =>
                {
                    _images.RemoveAt(imageIndex);
                    RefreshImageList();
                })
                {
                    text = "−",
                    style =
                    {
                        width = 25,
                    },
                };

                row.Add(removeButton);
                _imagesScrollView.Add(row);
            }

            _clearButton?.SetEnabled(_images.Count > 0);

            foreach (var button in _operationButtons)
                button.SetEnabled(_images.Count > 0);
        }

        private void RefreshStatus()
        {
            if (_statusLabel == null)
                return;

            _statusLabel.text = _statusMessage ?? string.Empty;
            _statusLabel.style.display = string.IsNullOrEmpty(_statusMessage)
                ? DisplayStyle.None
                : DisplayStyle.Flex;
        }

        private void SetImages(IEnumerable<Object> selectedObjects)
        {
            _images.Clear();
            AddSelectedImages(selectedObjects);
            RefreshImageList();
            RefreshStatus();
        }

        private void AddSelectedImages(IEnumerable<Object> selectedObjects)
        {
            foreach (var obj in selectedObjects)
            {
                if (IsPng(obj) && !_images.Contains(obj))
                    _images.Add(obj);
            }

            _statusMessage = $"{_images.Count} PNG image(s) in the list.";
        }

        private static bool IsPng(Object obj)
        {
            if (!obj)
                return false;

            string path = AssetDatabase.GetAssetPath(obj);
            return !string.IsNullOrEmpty(path) &&
                   Path.GetExtension(path).Equals(".png", StringComparison.OrdinalIgnoreCase);
        }

        private void ApplyOperation(CanvasOperation operation)
        {
            var paths = new List<string>();
            var uniquePaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            int skipped = 0;

            foreach (var image in _images)
            {
                if (!IsPng(image))
                {
                    skipped++;
                    continue;
                }

                string path = AssetDatabase.GetAssetPath(image);

                if (uniquePaths.Add(path))
                    paths.Add(path);
                else
                    skipped++;
            }

            if (paths.Count == 0)
            {
                _statusMessage = "Add at least one valid PNG image to the list.";
                return;
            }

            string operationName = GetOperationName(operation);

            if (!EditorUtility.DisplayDialog(
                    "Change PNG Canvas",
                    $"{operationName} for {paths.Count} PNG file(s)? This will overwrite the original files.",
                    "Apply",
                    "Cancel"))
                return;

            int changed = 0;
            bool assetEditingStarted = false;

            try
            {
                AssetDatabase.StartAssetEditing();
                assetEditingStarted = true;

                foreach (string path in paths)
                {
                    try
                    {
                        if (ChangePng(path, operation, _leftMargin, _topMargin, _rightMargin, _bottomMargin))
                            changed++;
                        else
                            skipped++;
                    }
                    catch (Exception exception)
                    {
                        skipped++;
                        Debug.LogError($"Failed to process PNG '{path}': {exception.Message}");
                    }
                }
            }
            finally
            {
                if (assetEditingStarted)
                    AssetDatabase.StopAssetEditing();

                AssetDatabase.Refresh();
            }

            _statusMessage = $"{operationName} finished. Changed: {changed}, skipped: {skipped}.";
            Debug.Log(_statusMessage);
        }

        private static bool ChangePng(
            string assetPath,
            CanvasOperation operation,
            int leftMargin,
            int topMargin,
            int rightMargin,
            int bottomMargin)
        {
            string fullPath = Path.GetFullPath(assetPath);
            var source = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            Texture2D changed = null;

            try
            {
                if (!source.LoadImage(File.ReadAllBytes(fullPath), false))
                    throw new InvalidDataException("The file could not be decoded as a PNG image.");

                int sourceWidth = source.width;
                int sourceHeight = source.height;
                var sourcePixels = source.GetPixels32();
                FindContentBounds(sourcePixels, sourceWidth, sourceHeight,
                    out int minX, out int minY, out int maxX, out int maxY);

                if (maxX < minX || maxY < minY)
                    return false;

                bool expand = operation == CanvasOperation.ExpandSpace;
                int copyMinX = expand ? 0 : minX;
                int copyMinY = expand ? 0 : minY;
                int copyWidth = expand ? sourceWidth : maxX - minX + 1;
                int copyHeight = expand ? sourceHeight : maxY - minY + 1;
                int left = operation == CanvasOperation.RemoveEmptySpaces ? 0 : leftMargin;
                int top = operation == CanvasOperation.RemoveEmptySpaces ? 0 : topMargin;
                int right = operation == CanvasOperation.RemoveEmptySpaces ? 0 : rightMargin;
                int bottom = operation == CanvasOperation.RemoveEmptySpaces ? 0 : bottomMargin;
                int newWidth = checked(copyWidth + left + right);
                int newHeight = checked(copyHeight + top + bottom);

                if (copyMinX == 0 && copyMinY == 0 && copyWidth == sourceWidth && copyHeight == sourceHeight &&
                    left == 0 && top == 0 && right == 0 && bottom == 0)
                    return false;

                changed = new Texture2D(newWidth, newHeight, TextureFormat.RGBA32, false);
                var newPixels = new Color32[checked(newWidth * newHeight)];

                for (int y = 0; y < copyHeight; y++)
                {
                    for (int x = 0; x < copyWidth; x++)
                    {
                        int sourceIndex = (y + copyMinY) * sourceWidth + x + copyMinX;
                        int targetIndex = (y + bottom) * newWidth + x + left;
                        newPixels[targetIndex] = sourcePixels[sourceIndex];
                    }
                }

                changed.SetPixels32(newPixels);
                changed.Apply();

                byte[] pngData = changed.EncodeToPNG();

                if (pngData == null || pngData.Length == 0)
                    throw new InvalidDataException("The processed image could not be encoded as a PNG.");

                File.WriteAllBytes(fullPath, pngData);
                Debug.Log(
                    $"{GetOperationName(operation)} {Path.GetFileName(assetPath)}: " +
                    $"{sourceWidth}x{sourceHeight} → {newWidth}x{newHeight}");
                return true;
            }
            finally
            {
                DestroyImmediate(source);

                if (changed)
                    DestroyImmediate(changed);
            }
        }

        private static void FindContentBounds(
            Color32[] pixels,
            int width,
            int height,
            out int minX,
            out int minY,
            out int maxX,
            out int maxY)
        {
            minX = width;
            minY = height;
            maxX = -1;
            maxY = -1;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (pixels[y * width + x].a == 0)
                        continue;

                    minX = Mathf.Min(minX, x);
                    minY = Mathf.Min(minY, y);
                    maxX = Mathf.Max(maxX, x);
                    maxY = Mathf.Max(maxY, y);
                }
            }
        }

        private static string GetOperationName(CanvasOperation operation) =>
            operation switch
            {
                CanvasOperation.RemoveEmptySpaces => "Remove Empty Spaces",
                CanvasOperation.SetSpace => "Set Space",
                CanvasOperation.ExpandSpace => "Expand Space",
                _ => throw new ArgumentOutOfRangeException(nameof(operation), operation, null)
            };

        private enum CanvasOperation
        {
            RemoveEmptySpaces,
            SetSpace,
            ExpandSpace
        }
    }
}