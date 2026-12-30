using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Util.UnityUtil.Extensions
{
    public static class GameObjectExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Transform GetParent(this GameObject gameObject) =>
            gameObject.transform.parent;

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static GameObject GetParentObject(this GameObject gameObject) =>
            gameObject.transform.parent.gameObject;
    }
}