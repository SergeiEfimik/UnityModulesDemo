using UnityEngine;

namespace Modules.Animations
{
    public static partial class AnimatorParameter
    {
        public static readonly int IsOpen = Animator.StringToHash(nameof(IsOpen));
        public static readonly int IsActive = Animator.StringToHash(nameof(IsActive));
        public static readonly int IsMoving = Animator.StringToHash(nameof(IsMoving));
        public static readonly int Disabled = Animator.StringToHash(nameof(Disabled));
    }
}