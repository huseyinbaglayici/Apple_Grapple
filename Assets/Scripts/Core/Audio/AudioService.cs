using System.Collections.Generic;
using UnityEngine;

namespace Project.Core.Audio
{
    public sealed class AudioService : MonoBehaviour
    {
        [SerializeField, Range(1, 16)] private int _sfxSourceCount = 8;

        private readonly HashSet<string> _warnedIds = new();
        private AudioLibrary _library;
        private AudioSource _music;
        private AudioSource[] _sfx;
        private int _nextSfx;
        private string _currentMusicId;
        private bool _sfxMuted;

        public void Init(AudioLibrary library)
        {
            _library = library;
            _music = CreateSource("Music", loop: true);
            _sfx = new AudioSource[_sfxSourceCount];
            for (var i = 0; i < _sfx.Length; i++) _sfx[i] = CreateSource($"Sfx {i}", loop: false);
        }

        public void PlaySfx(string id)
        {
            if (_sfxMuted || !TryClip(id, out var entry)) return;
            var source = _sfx[_nextSfx];
            _nextSfx = (_nextSfx + 1) % _sfx.Length;
            source.clip = entry.PickClip();
            source.volume = entry.Volume;
            source.pitch = entry.PickPitch();
            source.Play();
        }

        public void PlayMusic(string id)
        {
            if (id == _currentMusicId) return;
            _currentMusicId = id;
            if (!TryClip(id, out var entry))
            {
                _music.Stop();
                return;
            }
            _music.clip = entry.PickClip();
            _music.volume = entry.Volume;
            _music.Play();
        }

        public void SetMusicMuted(bool muted) => _music.mute = muted;

        public void SetSfxMuted(bool muted) => _sfxMuted = muted;

        private bool TryClip(string id, out AudioLibrary.Entry entry)
        {
            if (_library.TryGet(id, out entry) && entry.HasClip) return true;
            if (_warnedIds.Add(id)) Debug.LogWarning($"[Audio] Id '{id}' is missing or has no clip in the AudioLibrary.");
            return false;
        }

        private AudioSource CreateSource(string sourceName, bool loop)
        {
            var go = new GameObject(sourceName);
            go.transform.SetParent(transform, false);
            var source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            return source;
        }
    }
}
