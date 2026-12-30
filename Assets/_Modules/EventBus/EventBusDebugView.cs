using System;
using System.Collections.Generic;
using System.Globalization;
using Modules.Tools.Debug;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Modules.EventBus
{
    public sealed class EventBusDebugView : MonoBehaviour
    {
        [HorizontalGroup(130, LabelWidth = 80)]
        [SerializeField] private int _eventsLimit = 200;

        [PropertyOrder(-1)]
        [HorizontalGroup(100, LabelWidth = 65)]
        [ShowInInspector, ReadOnly]
        private bool _isEnabled;

        [ListDrawerSettings(DefaultExpandedState = true, DraggableItems = false)]
        [SerializeField] private List<string> _ignore;

        [PropertyOrder(999)]
        [ShowInInspector, ReadOnly, HideLabel]
        [ListDrawerSettings(ShowFoldout = false, IsReadOnly = true)]
        private readonly LinkedList<DebugData> _events = new();

        public void Log<TEvent>(int subscribersCount) where TEvent : struct
        {
            if (!_isEnabled)
                return;

            string eventName = typeof(TEvent).Name;

            if (_ignore.Contains(eventName))
                return;

            this.Log($"Fire global event [{eventName}] to ({subscribersCount}) subscribers");

            _events.AddFirst(new DebugData(
                DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture),
                subscribersCount,
                eventName));

            if (_events.Count > _eventsLimit)
                _events.RemoveLast();
        }

        [HideIf("_isEnabled")]
        [Button(ButtonSizes.Large), HorizontalGroup("Buttons")]
        private void Enable() => _isEnabled = true;

        [ShowIf("_isEnabled")]
        [Button(ButtonSizes.Large), HorizontalGroup("Buttons")]
        private void Disable() => _isEnabled = false;

        [Button(ButtonSizes.Large), HorizontalGroup("Buttons")]
        private void Clear() => _events.Clear();

        [InlineProperty]
        private struct DebugData
        {
            [HorizontalGroup(80), ShowInInspector, HideLabel]
            private readonly string _time;

            [HorizontalGroup(30), ShowInInspector, HideLabel]
            private readonly int _subscribersCount;

            [HorizontalGroup, ShowInInspector, HideLabel]
            private readonly string _name;

            public DebugData(string time, int subscribersCount, string name)
            {
                _time = time;
                _subscribersCount = subscribersCount;
                _name = name;
            }
        }
    }
}