using DG.Tweening;
using Project.Common.Tweening;
using Project.Core.Events;
using Project.Core.Services;
using Project.Game.Controllers.Unit;
using Project.Game.Helpers.Enums;
using Project.Game.Models;
using Project.Game.Services;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Game.UI
{
    public sealed class ResultPage : MonoBehaviour
    {
        private const float HeroInDuration = 0.5f;
        private const float HeroOvershoot = 2f;
        private const float PopDuration = 0.35f;
        private const float NameplatePopDuration = 0.3f;
        private const float LetterOvershoot = 3f;
        private const float ConfettiShareOfLetters = 0.5f;
        private const float GlowInDelay = 0.05f;
        private const float GlowInDuration = 0.45f;
        private const float SpotlightDelay = 0.3f;
        private static readonly (float Alpha, float Duration)[] SpotlightFlicker =
            { (1f, 0.06f), (0.15f, 0.06f), (1f, 0.05f), (0.4f, 0.05f), (1f, 0.08f) };

        [SerializeField] private GameState _showOn = GameState.Won;
        [SerializeField] private CanvasGroup _content;
        [Tooltip("Overlay HUD, hidden while shown.")]
        [SerializeField] private Canvas _hud;
        [SerializeField] private NameplateUI _nameplate;
        [SerializeField] private UnitFactoryController _units;
        [SerializeField] private Button _continueButton;
        [SerializeField, Min(0f)] private float _buttonDelay = 1.5f;

        [Header("Hero")]
        [SerializeField] private RectTransform _hero;
        [SerializeField, Min(0f)] private float _heroDelay = 0.1f;
        [Tooltip("0 pops in; above 0 drops from this height and bounces.")]
        [SerializeField, Min(0f)] private float _heroDropHeight;
        [SerializeField] private Vector2 _idleSquash = new(1.04f, 0.96f);
        [SerializeField, Min(0.05f)] private float _idleDuration = 0.45f;

        [Header("Title")]
        [Tooltip("One child per letter; animated in child order.")]
        [SerializeField] private RectTransform _titleLetters;
        [SerializeField, Min(0f)] private float _titleDelay = 0.45f;
        [SerializeField, Min(0f)] private float _letterInterval = 0.08f;
        [Tooltip("Drop height per letter.")]
        [SerializeField, Min(0f)] private float _letterDrop = 90f;
        [SerializeField] private Ease _letterEase = Ease.OutBack;

        [Header("Extras (optional)")]
        [Tooltip("Spinning light rays behind the hero.")]
        [SerializeField] private RectTransform _glow;
        [Tooltip("Degrees per second.")]
        [SerializeField, Min(1f)] private float _glowSpin = 25f;
        [Tooltip("Flickering spotlight on the hero.")]
        [SerializeField] private Image _spotlight;
        [Tooltip("Played once the title is half in.")]
        [SerializeField] private ParticleSystem[] _confettiBursts;

        private Sequence _sequence;
        private Tween _glowTween;
        private Tween _idleTween;

        private void Awake()
        {
            _content.gameObject.SetActive(false);
            _continueButton.onClick.AddListener(OnContinue);
        }

        private void OnEnable() => EventBus<GameStateChanged>.Subscribe(OnGameStateChanged);

        private void OnDisable()
        {
            EventBus<GameStateChanged>.Unsubscribe(OnGameStateChanged);
            _sequence?.Kill();
            _glowTween?.Kill();
            _idleTween?.Kill();
        }

        private void OnGameStateChanged(GameStateChanged evt)
        {
            if (evt.State == _showOn) Show();
        }

        private void Show()
        {
            _content.gameObject.SetActive(true);
            _hud.enabled = false;
            var profile = _units.PlayerProfile;
            _nameplate.Set(profile.Nickname, profile.Flag);
            _nameplate.transform.localScale = Vector3.zero;
            _continueButton.transform.localScale = Vector3.zero;
            foreach (var burst in _confettiBursts) burst.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            _sequence = DOTween.Sequence().SetUpdate(true)
                .Insert(0f, TweenPresets.FadeIn(_content))
                .Insert(_heroDelay, HeroIn())
                .InsertCallback(_heroDelay + HeroInDuration, StartIdle)
                .Insert(_heroDelay + HeroInDuration,
                    _nameplate.transform.DOScale(1f, NameplatePopDuration).SetEase(Ease.OutBack))
                .Insert(_buttonDelay, _continueButton.transform.DOScale(1f, PopDuration).SetEase(Ease.OutBack));
            AddTitle();
            AddExtras();
        }

        private Tween HeroIn()
        {
            if (_heroDropHeight <= 0f)
            {
                _hero.localScale = Vector3.zero;
                return _hero.DOScale(1f, HeroInDuration).SetEase(Ease.OutBack, HeroOvershoot);
            }

            var position = _hero.anchoredPosition;
            _hero.anchoredPosition = position + Vector2.up * _heroDropHeight;
            return _hero.DOAnchorPos(position, HeroInDuration).SetEase(Ease.OutBounce);
        }

        private void AddTitle()
        {
            var count = _titleLetters.childCount;
            for (var i = 0; i < count; i++)
            {
                var letter = (RectTransform)_titleLetters.GetChild(i);
                var place = letter.anchoredPosition;
                letter.anchoredPosition = place + Vector2.up * _letterDrop;
                letter.localScale = Vector3.zero;
                var at = _titleDelay + i * _letterInterval;
                _sequence.Insert(at, letter.DOScale(1f, PopDuration).SetEase(Ease.OutBack, LetterOvershoot));
                _sequence.Insert(at, letter.DOAnchorPos(place, PopDuration).SetEase(_letterEase));
            }

            _sequence.InsertCallback(_titleDelay + count * _letterInterval * ConfettiShareOfLetters, BurstConfetti);
        }

        private void AddExtras()
        {
            if (_glow != null)
            {
                _glow.localScale = Vector3.zero;
                _sequence.Insert(GlowInDelay, _glow.DOScale(1f, GlowInDuration).SetEase(Ease.OutBack));
                _glowTween = _glow.DORotate(new Vector3(0f, 0f, -360f), 360f / _glowSpin, RotateMode.FastBeyond360)
                    .SetEase(Ease.Linear).SetLoops(-1).SetUpdate(true);
            }

            if (_spotlight != null)
            {
                var full = _spotlight.color.a;
                _spotlight.color = new Color(_spotlight.color.r, _spotlight.color.g, _spotlight.color.b, 0f);
                var flicker = DOTween.Sequence();
                foreach (var (alpha, duration) in SpotlightFlicker) flicker.Append(_spotlight.DOFade(full * alpha, duration));
                _sequence.Insert(_heroDelay + SpotlightDelay, flicker);
            }
        }

        private void StartIdle() =>
            _idleTween = _hero.DOScale(new Vector3(_idleSquash.x, _idleSquash.y, 1f), _idleDuration)
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);

        private void BurstConfetti()
        {
            foreach (var burst in _confettiBursts) burst.Play(true);
        }

        private async void OnContinue()
        {
            _continueButton.interactable = false;
            await AppServices.Get<SceneTransitionService>().GoToMenuAsync();
        }
    }
}