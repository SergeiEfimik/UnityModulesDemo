using System.Runtime.CompilerServices;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Modules.Util.UnityUtil.Extensions
{
    public static class UnityButtonExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Subscribe(this Button button, UnityAction action) => button.onClick.AddListener(action);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void UnSubscribe(this Button button, UnityAction action) => button.onClick.RemoveListener(action);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void UnSubscribeAll(this Button button) => button.onClick.RemoveAllListeners();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void ReSubscribe(this Button button, UnityAction action)
        {
            button.onClick.RemoveListener(action);
            button.onClick.AddListener(action);
        }
    }
}