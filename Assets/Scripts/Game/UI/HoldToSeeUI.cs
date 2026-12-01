using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Game.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class HoldToSeeUI : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField, Min(0f)] private float _fadeDuration = 0.15f;

        private CanvasGroup _group;
        private Tween _fade;
        private int _heldPointers;

        private void Awake() => _group = GetComponent<CanvasGroup>();

        private void OnDisable()
        {
            _fade?.Kill();
            _heldPointers = 0;
            _group.alpha = 1f;
            _group.interactable = true;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_heldPointers++ == 0) FadeTo(0f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (_heldPointers > 0 && --_heldPointers == 0) FadeTo(1f);
        }

        private void FadeTo(float alpha)
        {
            _group.interactable = alpha > 0f;
            _fade?.Kill();
            _fade = _group.DOFade(alpha, _fadeDuration).SetUpdate(true);
        }
    }
}
