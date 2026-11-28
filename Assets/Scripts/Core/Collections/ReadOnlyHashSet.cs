using System.Collections.Generic;

namespace Project.Core.Collections
{
    public readonly struct ReadOnlyHashSet<T>
    {
        private readonly HashSet<T> _set;

        public ReadOnlyHashSet(HashSet<T> set) => _set = set;

        public int Count => _set.Count;

        public HashSet<T>.Enumerator GetEnumerator() => _set.GetEnumerator();
    }
}
