using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Core.Events
{
    public interface IEvent { }

    public static class EventBus<T> where T : struct, IEvent
    {
        private static readonly List<Action<T>> Handlers = new();
        private static readonly List<Action<T>> Snapshot = new();

        static EventBus() => EventBusReset.Register(Handlers.Clear);

        public static void Subscribe(Action<T> handler)
        {
            if (!Handlers.Contains(handler)) Handlers.Add(handler);
        }

        public static void Unsubscribe(Action<T> handler) => Handlers.Remove(handler);

        public static void Raise(T evt)
        {
            Snapshot.Clear();
            Snapshot.AddRange(Handlers);
            // One failing listener must not stop the others.
            foreach (var handler in Snapshot)
            {
                try { handler(evt); }
                catch (Exception e) { Debug.LogException(e); }
            }
            Snapshot.Clear();
        }
    }

    internal static class EventBusReset
    {
        private static readonly List<Action> Clearers = new();

        public static void Register(Action clear) => Clearers.Add(clear);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay()
        {
            foreach (var clear in Clearers) clear();
        }
    }
}
