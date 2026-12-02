using System;
using DG.Tweening;
using Project.Common.Tweening;
using UnityEngine;

namespace Project.Common.UI.Popups
{
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class PopupBase : MonoBehaviour
    {
        [SerializeField] private RectTransform _content;

        private CanvasGroup _group;
        private bool _isOpen;

        public event Action Closed;

        protected virtual void Awake() => _group = GetComponent<CanvasGroup>();

        internal void Show()
        {
            _isOpen = true;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            _group.interactable = false;
            OnShow();
            TweenPresets.PopIn(_content);
            TweenPresets.FadeIn(_group).OnComplete(() => _group.interactable = true);
        }

        public void Close()
        {
            if (!_isOpen) return;
            _isOpen = false;
            _group.interactable = false;
            TweenPresets.PopOut(_content);
            TweenPresets.FadeOut(_group).OnComplete(Hide);
        }

        internal void CloseImmediately()
        {
            if (!_isOpen) return;
            _isOpen = false;
            _content.DOKill();
            _group.DOKill();
            Hide();
        }

        protected virtual void OnShow() { }

        private void Hide()
        {
            gameObject.SetActive(false);
            Closed?.Invoke();
        }
    }
}
