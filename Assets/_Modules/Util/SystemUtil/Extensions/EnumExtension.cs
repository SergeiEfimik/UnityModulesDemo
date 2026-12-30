using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Modules.Util.SystemUtil.Extensions
{
    public static class EnumExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsMin<T>(this T value) where T : Enum =>
            value.Equals(GetMin<T>());

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsMax<T>(this T value) where T : Enum =>
            value.Equals(GetMax<T>());

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetMin<T>() where T : Enum =>
            GetValues<T>().Min();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T GetMax<T>() where T : Enum =>
            GetValues<T>().Max();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<T> GetValuableList<T>() where T : Enum =>
            GetValues<T>().Where(e => (int)(object)e != 0).ToList();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static List<T> GetValues<T>() where T : Enum =>
            Enum.GetValues(typeof(T)).Cast<T>().ToList();

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string ToStingSnakeCase<T>(this T value) where T : Enum =>
            value.ToString().ToSnakeCase();
    }
}