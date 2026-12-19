using DG.Tweening;
using Project.Common.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Common.UI
{
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class BootLoadingPage : MonoBehaviour, ILoadingScreen
    {
        private const int FakeStepCount = 5;
        private const float FirstStepDuration = 1f;
        private const float StepFillShareOfRemaining = 0.5f;
        private const float StepDurationGrowth = 2f;
        private const float FakeProgressCap = 0.95f;
        private const float FastFillDuration = 0.15f;

        [SerializeField] private AspectRatioFitter _artwork;
        [SerializeField] private Image _backdrop;
        [SerializeField] private RectTransform _barFill;
        [Tooltip("If loading ends sooner, the bar fills up by this many seconds after the screen appeared.")]
        [SerializeField, Min(0f)] private float _minShowDuration = 1.5f;

        private CanvasGroup _group;
        private Tween _fillTween;
        private float _shownAt;

        private void Awake() => _group = GetComponent<CanvasGroup>();

        private void OnEnable() => UpdateArtwork();

        private void OnRectTransformDimensionsChange()
        {
            if (isActiveAndEnabled) UpdateArtwork();
        }

        private void UpdateArtwork()
        {
            var rect = ((RectTransform)transform).rect;
            var showSides = rect.width > rect.height * _artwork.aspectRatio;
            _artwork.aspectMode = showSides
                ? AspectRatioFitter.AspectMode.FitInParent
                : AspectRatioFitter.AspectMode.EnvelopeParent;
            _backdrop.enabled = showSides;
        }

        private void OnDestroy() => _fillTween?.Kill();

        public async Awaitable ShowAsync()
        {
            gameObject.SetActive(true);
            _group.alpha = 1f;
            _group.blocksRaycasts = true;
            SetProgress(0f);
            _shownAt = Time.time;
            _fillTween = FakeFill();
            await Awaitable.NextFrameAsync();
        }

        public async Awaitable HideAsync()
        {
            _fillTween.Kill();
            var timeLeft = _minShowDuration - (Time.time - _shownAt);
            _fillTween = FillTo(1f, Mathf.Max(timeLeft, FastFillDuration));
            await _fillTween.AwaitCompletion();
            await TweenPresets.FadeOut(_group).AwaitCompletion();
            _group.blocksRaycasts = false;
            gameObject.SetActive(false);
        }

        private Sequence FakeFill()
        {
            var sequence = DOTween.Sequence();
            var progress = 0f;
            var duration = FirstStepDuration;
            for (var step = 0; step < FakeStepCount; step++)
            {
                progress = Mathf.Min(Mathf.Lerp(progress, 1f, StepFillShareOfRemaining), FakeProgressCap);
                sequence.Append(FillTo(progress, duration));
                duration *= StepDurationGrowth;
            }
            return sequence;
        }

        private Tweener FillTo(float progress, float duration) =>
            DOTween.To(() => _barFill.anchorMax.x, SetProgress, progress, duration).SetEase(Ease.Linear);

        private void SetProgress(float progress) => _barFill.anchorMax = new Vector2(progress, 1f);
    }
}
