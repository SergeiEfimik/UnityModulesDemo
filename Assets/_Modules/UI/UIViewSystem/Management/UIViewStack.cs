using System;
using System.Collections.Generic;
using Modules.UI.UIViewSystem.Base;

namespace Modules.UI.UIViewSystem.Management
{
    public sealed class UIViewStack
    {
        private readonly Stack<(Type type, BaseUIViewContext context)> _stack = new();

        public int Count => _stack.Count;

        public void Push(Type type, BaseUIViewContext context) => _stack.Push((type, context));

        public (Type type, BaseUIViewContext context) Pop() => _stack.Pop();

        public void Clear() => _stack.Clear();
    }
}