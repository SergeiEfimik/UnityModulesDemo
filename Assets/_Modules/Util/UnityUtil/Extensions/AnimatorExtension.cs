using System.Runtime.CompilerServices;
using UnityEngine;

namespace Modules.Util.UnityUtil.Extensions
{
    public static class AnimatorExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool InEmptyState(this Animator animator) =>
            animator.GetCurrentAnimatorStateInfo(0).IsName("Empty");
    }
}