using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Modules.Util.SystemUtil.Extensions
{
    public static class StringExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static bool IsNullOrEmpty(this string value) =>
            string.IsNullOrEmpty(value);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static T FromJson<T>(this string json) =>
            JsonUtility.FromJson<T>(json);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string ToSnakeCase(this string text)
        {
            return text.IsNullOrEmpty()
                ? string.Empty
                : Regex.Replace(text, "([a-z0-9])([A-Z])", "$1_$2").ToLower();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static string RemoveNewLines(this string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            var sb = new StringBuilder(value.Length);

            foreach (char c in value)
            {
                if (c != '\n' && c != '\r')
                    sb.Append(c);
            }

            return sb.ToString();
        }
    }
}