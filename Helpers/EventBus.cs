// File: Helpers/EventBus.cs
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace CodingPractice.Helpers
{
    /* Q05 Question: 5️⃣ In-memory event bus
    Mini Event Bus inside application
    Scenario:
        You want loose coupling between parts of your app.

    Question:
        Implement event bus like:
        EventBus.Subscribe("OrderCreated", callback);
        EventBus.Publish("OrderCreated", payload);
    */
    public class EventBus
    {
        private readonly ConcurrentDictionary<string, List<Action<object?>>> _handlers = 
        new ConcurrentDictionary<string, List<Action<object?>>>();

        public void Subscribe(string topic, Action<object?> handler)
        {
            var list = _handlers.GetOrAdd(topic, _ => new List<Action<object?>>());
            lock(list)
            {
                list.Add(handler);
            }
        }

        public void Publish (string topic, object? payload = null)
        {
            if (! _handlers.TryGetValue(topic, out var list))
            return;

            List<Action<object?>> snapshot;
            lock(list)
            {
                snapshot = new List<Action<object?>>(list);
            }
            foreach(var handler in snapshot)
            {
                handler(payload);
            }
        }
    }
}