using TMPro;
using UnityEngine;
using UnityEngine.Splines;
using UnityEngine.UI;
using VHierarchy;

namespace Modules.ForThirdParty.VHierarchyUtils.Editor
{
    public sealed class AutoIconsForVHierarchy
    {
        [Rule]
        private static void AutoIconsRule(ObjectInfo objectInfo)
        {
            if (objectInfo.gameObject.GetComponent<Button>())
                objectInfo.color = (int)Colors.Purple;
            else if (objectInfo.gameObject.GetComponent<Image>())
                objectInfo.color = (int)Colors.Green;
            else if (objectInfo.gameObject.GetComponent<TextMeshProUGUI>())
                objectInfo.color = (int)Colors.Blue;
            else if (objectInfo.gameObject.GetComponent<SpriteRenderer>())
                objectInfo.color = (int)Colors.Green;
            else if (objectInfo.gameObject.GetComponent<Light>())
                objectInfo.color = (int)Colors.Yellow;
            else if (objectInfo.gameObject.GetComponent<SplineContainer>())
                objectInfo.color = (int)Colors.Orange;
            else if (objectInfo.gameObject.GetComponent<ParticleSystem>())
                objectInfo.color = (int)Colors.Cyan;
        }

        private enum Colors
        {
            None = 0,
            Black = 1,
            Red = 2,
            Yellow = 3,
            Green = 4,
            DarkGreen = 5,
            Cyan = 6,
            Blue = 7,
            Purple = 8,
            Magenta = 9,
            Orange = 10,
        }
    }
}