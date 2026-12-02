using DG.Tweening;
using Project.Common.Tween;
using Project.Core.Audio;
using Project.Core.Services;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.Common.UI
{
    public sealed class ButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
    {
        private Selectable _selectable;
        private Tweener _tween;
        private TweenCallback _resumeOthers;
        private bool _isPressed;

        private bool IsInteractable => _selectable == null || _selectable.IsInteractable();

        private void Awake()
        {
            _selectable = GetComponent<Selectable>();
            _resumeOthers = () => DOTween.Play(transform);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (!IsInteractable) return;
            _isPressed = true;
            _tween?.Kill();
            // Idle loops on this button (e.g. the Play pulse) would fight the press scale.
            DOTween.Pause(transform);
            _tween = TweenPresets.Press(transform);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_isPressed) return;
            _isPressed = false;
            _tween?.Kill();
            _tween = TweenPresets.Release(transform).OnComplete(_resumeOthers);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsInteractable) return;
            AppServices.Get<AudioService>().PlaySfx(AudioIds.UiClick);
        }

        private void OnDisable()
        {
            if (_isPressed || _tween.IsActive())
            {
                _tween?.Kill();
                DOTween.Play(transform);
            }
            _isPressed = false;
            transform.localScale = Vector3.one;
        }
    }
}
