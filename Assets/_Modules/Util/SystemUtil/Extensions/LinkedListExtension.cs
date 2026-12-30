using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Modules.Util.SystemUtil.Extensions
{
    public static class LinkedListExtension
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void RemoveNulls<T>(this LinkedList<T> list)
        {
            if (list == null)
                return;

            var node = list.First;

            while (node != null)
            {
                var nextNode = node.Next;

                if (node.Value == null)
                    list.Remove(node);

                node = nextNode;
            }
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void SetLast<T>(this LinkedList<T> list, T value)
        {
            if (list == null || value == null)
                return;

            var node = list.Find(value);

            if (node == null)
            {
                list.AddLast(value);
            }
            else
            {
                list.Remove(node);
                list.AddLast(node);
            }
        }
    }
}