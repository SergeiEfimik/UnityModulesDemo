using System;

namespace Modules.EventBus
{
    public interface IEventBus
    {
        void Publish<TEvent>(TEvent @event) where TEvent : struct;
        void Subscribe<TEvent>(Action<TEvent> action) where TEvent : struct;
        void Unsubscribe<TEvent>(Action<TEvent> action) where TEvent : struct;
        void Clear<TEvent>() where TEvent : struct;
    }
}