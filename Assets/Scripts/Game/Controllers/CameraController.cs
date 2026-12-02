using DG.Tweening;
using Project.Core.Events;
using Project.Game.Models;
using UnityEngine;

namespace Project.Game.Controllers
{
    [RequireComponent(typeof(Camera))]
    public sealed class CameraController : MonoBehaviour
    {
        [Header("Shake")]
        [SerializeField, Min(0f)] private float _shakeDuration = 0.18f;
        [SerializeField, Min(0f)] private float _shakeStrength = 0.3f;
        [SerializeField, Min(0)] private int _shakeVibrato = 7;
        [SerializeField, Range(0f, 90f)] private float _shakeRandomness = 0.1f;
        [Tooltip("Minimum time between two shakes.")]
        [SerializeField, Min(0f)] private float _shakeCooldown = 0.5f;

        private Camera _camera;
        private Transform _target;
        private Vector3 _shakeOffset;
        private Tween _shakeTween;
        private float _nextShakeTime;

        private void Awake() => _camera = GetComponent<Camera>();

        private void OnEnable() => EventBus<SwordsClashed>.Subscribe(OnSwordsClashed);

        private void OnDisable()
        {
            EventBus<SwordsClashed>.Unsubscribe(OnSwordsClashed);
            _shakeTween?.Kill();
            _shakeOffset = Vector3.zero;
        }

        private void LateUpdate()
        {
            if (_target == null) return;
            var position = _target.position;
            transform.position = new Vector3(position.x, position.y, transform.position.z) + _shakeOffset;
        }

        public void SetTarget(Transform target)
        {
            _target = target;
            LateUpdate();
        }

        public bool IsInView(Vector2 point, float margin)
        {
            var halfHeight = _camera.orthographicSize + margin;
            var halfWidth = _camera.orthographicSize * _camera.aspect + margin;
            var offset = point - (Vector2)transform.position;
            return Mathf.Abs(offset.x) < halfWidth && Mathf.Abs(offset.y) < halfHeight;
        }

        // Only the followed unit's own clashes; fights elsewhere on screen don't shake it.
        private void OnSwordsClashed(SwordsClashed evt)
        {
            if (!evt.Involves(_target) || Time.time < _nextShakeTime) return;
            _nextShakeTime = Time.time + _shakeCooldown;
            _shakeTween?.Kill();
            _shakeTween = DOTween.Shake(() => _shakeOffset, offset => _shakeOffset = offset, _shakeDuration,
                    new Vector3(_shakeStrength, _shakeStrength, 0f), _shakeVibrato, _shakeRandomness)
                .OnComplete(() => _shakeOffset = Vector3.zero);
        }
    }
}