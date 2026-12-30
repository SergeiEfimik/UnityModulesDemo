using Sirenix.OdinInspector;
using UnityEngine;

namespace Modules.ForThirdParty.SpriteSpawnerUtils
{
    public sealed class FlipByRotation : MonoBehaviour
    {
        [SerializeField] private Transform[] _roots;

        [Button(ButtonSizes.Large, Name = "Flip If Rotation is 180"), GUIColor(0, 1, 0)]
        private void Flip()
        {
            if (_roots == null || _roots.Length == 0)
            {
                Debug.LogError("There aren't any roots in list");
                return;
            }

            for (int i = 0; i < _roots.Length; i++)
            {
                var root = _roots[i];

                if (!root)
                {
                    Debug.LogError($"Skip empty root: _roots[{i}]");
                    continue;
                }

                var children = root.GetComponentsInChildren<SpriteRenderer>();

                if (children == null || children.Length == 0)
                {
                    Debug.LogError($"There aren't any SpriteRenderers in root: _roots[{i}]");
                    continue;
                }

                foreach (var child in children)
                {
                    float currentRotation = child.transform.localRotation.eulerAngles.y;

                    const float extraRotate = 1f;

                    if (Mathf.Approximately(Mathf.Abs(currentRotation), 180f))
                    {
                        child.flipX = true;
                        child.transform.localRotation *= Quaternion.Euler(0, -currentRotation, 0);
                        child.transform.localRotation *= Quaternion.Euler(0, extraRotate, 0);
                    }
                    // HACK: to avoid extra resetting flip
                    else if (!Mathf.Approximately(Mathf.Abs(currentRotation), extraRotate) &&
                             currentRotation < extraRotate)
                    {
                        child.flipX = false;
                    }
                }
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (_roots == null || _roots.Length == 0)
                _roots = new[] { transform };
        }
#endif
    }
}