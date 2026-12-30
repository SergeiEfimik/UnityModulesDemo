using UnityEngine;

namespace Modules.Util.UnityUtil.Extensions
{
    public static class TransformExtension
    {
        public static string GetPath(this Transform transform)
        {
            return transform.parent
                ? $"{transform.parent.GetPath()}/{transform.name}"
                : $"{transform.name}";
        }
    }
}