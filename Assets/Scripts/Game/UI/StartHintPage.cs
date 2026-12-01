using DG.Tweening;
using Project.Core.Events;
using Project.Game.Helpers.Enums;
using Project.Game.Models;
using UnityEngine;

namespace Project.Game.UI
{
    public sealed class StartHintPage : MonoBehaviour
    {
        [Tooltip("Below the joystick, so it stays bright and touchable.")]
        [SerializeField] private GameObject _background;
        [Tooltip("Above the joystick; must not block touches.")]
        [SerializeField] private GameObject _content;
        [SerializeField] private Transform _hand;
        [SerializeField, Min(0f)] private float _handPressScale = 0.94f;
        [Tooltip("Seconds per half of the press loop.")]
        [SerializeField, Min(0.05f)] private float _handPressDuration = 1f;

        private Tween _handTween;

        private void OnEnable() => EventBus<GameStateChanged>.Subscribe(OnGameStateChanged);

        private void OnDisable()
        {
            EventBus<GameStateChanged>.Unsubscribe(OnGameStateChanged);
            _handTween?.Kill();
        }

        private void OnGameStateChanged(GameStateChanged evt) => SetVisible(evt.State == GameState.WaitingForInput);

        private void SetVisible(bool visible)
        {
            _background.SetActive(visible);
            _content.SetActive(visible);
            _handTween?.Kill();
            if (!visible) return;

            _hand.localScale = Vector3.one;
            _handTween = _hand.DOScale(_handPressScale, _handPressDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }
    }
}