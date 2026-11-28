using UnityEngine;

namespace Project.Core.CameraFit
{
    [ExecuteAlways]
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFitter : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float _designWidth = 10.8f;
        [SerializeField, Min(0.1f)] private float _designHeight = 19.2f;

        private Camera _camera;
        private Vector2Int _screen;

        private void OnEnable()
        {
            _camera = GetComponent<Camera>();
            _camera.orthographic = true;
            Apply();
        }

        private void Update()
        {
            if (_screen.x != Screen.width || _screen.y != Screen.height) Apply();
        }

        private void Apply()
        {
            _screen = new Vector2Int(Screen.width, Screen.height);
            if (_screen.x <= 0 || _screen.y <= 0) return;

            var aspect = (float)_screen.x / _screen.y;
            // Orthographic size is half the visible height.
            _camera.orthographicSize = 0.5f * Mathf.Max(_designWidth / aspect, _designHeight);
        }
    }
}
