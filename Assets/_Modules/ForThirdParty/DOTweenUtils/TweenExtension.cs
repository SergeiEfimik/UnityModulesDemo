#if DOTWEEN
using System.Runtime.CompilerServices;
using DG.Tweening;
using UnityEngine;

namespace Modules.ForThirdParty.DOTweenUtils
{
    public static class TweenExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsAnimationPlaying(this Tween tween) =>
            tween != null && tween.IsPlaying();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Tween SetLinkAndAutoKill(this Tween tween, GameObject gameObject) =>
            tween.SetLink(gameObject).SetAutoKill();
    }
}
#endif