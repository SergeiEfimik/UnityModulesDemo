using System;
using UnityEngine;

namespace Modules.Input
{
    public partial interface IInputService
    {
        public event Action UIAnyClickStarted;
        public event Action UIAllClickEnded;
        public event Action UIClickStarted;
        public event Action UIClickEnded;
        public event Action UIRightClickStarted;
        public event Action UIRightClickEnded;
        public event Action UIMiddleClickStarted;
        public event Action UIMiddleClickEnded;
        public event Action UICancel;

        public bool IsUIAnyClickPressed { get; }
        public bool IsUIClickPressed { get; }
        public bool IsUIRightClickPressed { get; }
        public bool IsUIMiddleClickPressed { get; }
        public Vector2 UIPoint { get; }
        public Vector2 Navigate { get; }
        public Vector2 ScrollWheel { get; }
    }
}