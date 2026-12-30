using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer;
using Object = UnityEngine.Object;

namespace Modules.EventBus
{
    public sealed class EventBus : IEventBus
    {
        private readonly Dictionary<Type, List<Delegate>> _subscribers = new();
#if UNITY_EDITOR
        private readonly EventBusDebugView _debugView;
#endif

        [Inject]
        public EventBus()
        {
#if UNITY_EDITOR
            var debugObject = new GameObject($"{nameof(EventBusDebugView)}");
            Object.DontDestroyOnLoad(debugObject);
            _debugView = debugObject.AddComponent<EventBusDebugView>();
#endif
        }

        public void Publish<TEvent>(TEvent @event) where TEvent : struct
        {
            if (!_subscribers.TryGetValue(typeof(TEvent), out var subscribers))
                return;
#if UNITY_EDITOR
            _debugView.Log<TEvent>(subscribers.Count);
#endif
            foreach (var subscriber in new List<Delegate>(subscribers))
                (subscriber as Action<TEvent>)?.Invoke(@event);
        }

        public void Subscribe<TEvent>(Action<TEvent> action) where TEvent : struct
        {
            var eventType = typeof(TEvent);

            if (!_subscribers.ContainsKey(eventType))
                _subscribers[eventType] = new List<Delegate>();

            _subscribers[eventType].Add(action);
        }

        public void Unsubscribe<TEvent>(Action<TEvent> action) where TEvent : struct
        {
            if (!_subscribers.TryGetValue(typeof(TEvent), out var subscriber))
                return;

            subscriber.Remove(action);
        }

        public void Clear<TEvent>() where TEvent : struct
        {
            _subscribers.Remove(typeof(TEvent));
        }
    }
}