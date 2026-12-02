using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Core.Audio
{
    [CreateAssetMenu(menuName = "Project/Audio Library", fileName = "AudioLibrary")]
    public sealed class AudioLibrary : ScriptableObject
    {
        [Serializable]
        public sealed class Entry
        {
            public string Id;
            [Tooltip("One is picked at random each time it plays.")]
            public AudioClip[] Clips = Array.Empty<AudioClip>();
            [Range(0f, 1f)] public float Volume = 1f;
            [Tooltip("Random pitch per play; (1, 1) keeps the original.")]
            public Vector2 PitchRange = Vector2.one;

            public bool HasClip => Clips.Length > 0 && Array.TrueForAll(Clips, clip => clip != null);
            public AudioClip PickClip() => Clips[UnityEngine.Random.Range(0, Clips.Length)];
            public float PickPitch() => UnityEngine.Random.Range(PitchRange.x, PitchRange.y);
        }

        [SerializeField] private List<Entry> _entries = new();

        private Dictionary<string, Entry> _lookup;

        public bool TryGet(string id, out Entry entry)
        {
            if (_lookup == null)
            {
                _lookup = new Dictionary<string, Entry>(_entries.Count);
                foreach (var e in _entries)
                    if (!string.IsNullOrEmpty(e.Id)) _lookup[e.Id] = e;
            }
            return _lookup.TryGetValue(id, out entry);
        }

        private void OnValidate() => _lookup = null;
    }
}
