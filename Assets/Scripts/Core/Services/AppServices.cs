using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Core.Services
{
    public static class AppServices
    {
        private static readonly Dictionary<Type, object> Registry = new();

        public static void Register<T>(T service) where T : class => Registry.Add(typeof(T), service);

        public static T Get<T>() where T : class
        {
            if (Registry.TryGetValue(typeof(T), out var service)) return (T)service;
            throw new InvalidOperationException(
                $"Service {typeof(T).Name} is not registered. Start the game from the Starter scene.");
        }

        public static void Clear()
        {
            foreach (var service in Registry.Values)
                if (service is IDisposable disposable) disposable.Dispose();
            Registry.Clear();
        }

        // Statics survive Play when domain reload is disabled.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay() => Registry.Clear();
    }
}
