using System;
using System.Collections.Generic;

namespace Project.Core.StateMachine
{
    public abstract class State
    {
        public virtual void Enter() { }
        public virtual void Exit() { }
        public virtual void Tick(float deltaTime) { }
    }

    public sealed class StateMachine<TKey> where TKey : struct, Enum
    {
        private readonly Dictionary<TKey, State> _states = new();
        private State _current;

        public TKey? CurrentKey { get; private set; }

        public StateMachine<TKey> Add(TKey key, State state)
        {
            _states[key] = state;
            return this;
        }

        public void ChangeState(TKey key)
        {
            var next = _states[key];
            _current?.Exit();
            _current = next;
            CurrentKey = key;
            _current.Enter();
        }

        public void Tick(float deltaTime) => _current?.Tick(deltaTime);
    }
}
