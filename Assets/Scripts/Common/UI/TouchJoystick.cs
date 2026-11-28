using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Common.UI
{
    public sealed class TouchJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private const int NoPointerId = int.MinValue;

        [SerializeField] private RectTransform _background;
        [SerializeField] private RectTransform _handle;
        [SerializeField, Min(1f)] private float _radius = 110f;
        [SerializeField, Range(0f, 1f)] private float _deadZone = 0.1f;
        [Tooltip("Where the joystick rests, 0..1 across this area.")]
        [SerializeField] private Vector2 _initialJoystickPosition = new(0.5f, 0.2f);

        private RectTransform _area;
        private int _pointerId = NoPointerId;

        private bool IsHeld => _pointerId != NoPointerId;

        public Vector2 Direction { get; private set; }

        public event Action Pressed;

        private void Awake()
        {
            _area = (RectTransform)transform;
            Release();
        }

        private void OnDisable() => Release();

        // Size is final only after the first layout pass and changes with orientation.
        private void OnRectTransformDimensionsChange()
        {
            if (_area != null && !IsHeld) MoveToRestPosition();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (IsHeld) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _area, eventData.position, eventData.pressEventCamera, out var localPoint)) return;

            _pointerId = eventData.pointerId;
            _background.localPosition = localPoint;
            OnDrag(eventData);
            Pressed?.Invoke();
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (eventData.pointerId != _pointerId) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    _background, eventData.position, eventData.pressEventCamera, out var offset)) return;

            var clamped = Vector2.ClampMagnitude(offset, _radius);
            _handle.localPosition = clamped;
            var input = clamped / _radius;
            Direction = input.magnitude < _deadZone ? Vector2.zero : input.normalized;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId == _pointerId) Release();
        }

        private void Release()
        {
            _pointerId = NoPointerId;
            Direction = Vector2.zero;
            _handle.localPosition = Vector3.zero;
            MoveToRestPosition();
        }

        private void MoveToRestPosition()
        {
            var rect = _area.rect;
            _background.localPosition = rect.min + Vector2.Scale(rect.size, _initialJoystickPosition);
        }
    }
}