using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Core.Debugging
{
    public sealed class DebugPanel : MonoBehaviour
    {
        private const float FpsRefreshInterval = 0.5f;
        private const float GoodFps = 55f;
        private const float OkFps = 30f;
        private const float ReferenceDpi = 160f;
        private const int ToggleTouchCount = 3;
        private const int FontSize = 14;
        private const float Margin = 8f;
        private const float FpsLabelWidth = 160f;
        private const float FpsLabelHeight = 22f;
        private const float ButtonHeight = 40f;
        private const float PanelHeightShare = 0.6f;

        private static readonly List<(string Label, Action Action)> Actions = new();

        [SerializeField] private bool _showFps = true;

        private bool _open;
        private float _fpsTimer;
        private int _frames;
        private float _fps;
        private string _fpsText;
        private GUIStyle _labelStyle;
        private Vector2 _scroll;

        [System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        public static void AddAction(string label, Action action)
        {
            RemoveAction(label);
            Actions.Add((label, action));
        }

        [System.Diagnostics.Conditional("UNITY_EDITOR"), System.Diagnostics.Conditional("DEVELOPMENT_BUILD")]
        public static void RemoveAction(string label) => Actions.RemoveAll(a => a.Label == label);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnPlay() => Actions.Clear();

        private void Awake()
        {
#if !(DEVELOPMENT_BUILD || UNITY_EDITOR)
            enabled = false;
#endif
        }

        private void Update()
        {
            _frames++;
            _fpsTimer += Time.unscaledDeltaTime;
            if (_fpsTimer >= FpsRefreshInterval)
            {
                _fps = _frames / _fpsTimer;
                _fpsText = $"{_fps:0} FPS";
                _frames = 0;
                _fpsTimer = 0f;
            }

            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame) _open = !_open;

            var touch = Touchscreen.current;
            if (touch != null && touch.touches.Count >= ToggleTouchCount && touch.touches[ToggleTouchCount - 1].press.wasPressedThisFrame) _open = !_open;
        }

        private void OnGUI()
        {
            var scale = Mathf.Max(1f, Screen.dpi / ReferenceDpi);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            _labelStyle ??= new GUIStyle(GUI.skin.label) { fontSize = FontSize, fontStyle = FontStyle.Bold };

            if (_showFps)
            {
                _labelStyle.normal.textColor = _fps >= GoodFps ? Color.green : _fps >= OkFps ? Color.yellow : Color.red;
                GUI.Label(new Rect(Margin, Margin, FpsLabelWidth, FpsLabelHeight), _fpsText, _labelStyle);
            }

            if (!_open) return;

            var width = Screen.width / scale - Margin * 2f;
            var height = Screen.height / scale * PanelHeightShare;
            GUILayout.BeginArea(new Rect(Margin, Margin * 2f + FpsLabelHeight, width, height), GUI.skin.box);
            GUILayout.Label($"Debug  |  {Application.version}  |  {SystemInfo.deviceModel}");
            _showFps = GUILayout.Toggle(_showFps, "Show FPS");
            _scroll = GUILayout.BeginScrollView(_scroll);
            foreach (var (label, action) in Actions)
            {
                if (!GUILayout.Button(label, GUILayout.Height(ButtonHeight))) continue;
                // A throwing action would otherwise leave the GUILayout areas unbalanced.
                try { action(); }
                catch (Exception e) { Debug.LogException(e); }
            }
            GUILayout.EndScrollView();
            if (GUILayout.Button("Close", GUILayout.Height(ButtonHeight))) _open = false;
            GUILayout.EndArea();
        }
    }
}
