using System.Collections.Generic;
using UnityEngine;

namespace Project.Common.UI.Popups
{
    public sealed class PopupService
    {
        private readonly Transform _root;
        private readonly Dictionary<PopupBase, PopupBase> _instances = new();
        private PopupBase _current;

        public PopupService(Transform root) => _root = root;

        public void Show(PopupBase prefab)
        {
            if (_current != null) return;
            if (!_instances.TryGetValue(prefab, out var popup))
            {
                popup = Object.Instantiate(prefab, _root, false);
                popup.name = prefab.name;
                popup.Closed += OnClosed;
                _instances[prefab] = popup;
            }

            _current = popup;
            popup.Show();
        }

        public void CloseCurrent()
        {
            if (_current != null) _current.CloseImmediately();
        }

        private void OnClosed() => _current = null;
    }
}
