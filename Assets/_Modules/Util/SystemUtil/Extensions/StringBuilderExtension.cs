using System.Runtime.CompilerServices;
using System.Text;

namespace Modules.Util.SystemUtil.Extensions
{
    public static class StringBuilderExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void RemoveLastSymbol(this StringBuilder sb)
        {
            if (sb.Length > 0)
                sb.Remove(sb.Length - 1, 1);
        }
    }
}