using DG.Tweening;
using Project.Common.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Common.UI
{
    [RequireComponent(typeof(CanvasGroup), typeof(Image))]
    public sealed class LoadingPage : MonoBehaviour
    {
        private const string Dots = ". . .";
        private const int DotCount = 3;
        private const float IrisOverscanPixels = 8f;
        private static readonly int RadiusId = Shader.PropertyToID("_Radius");

        [Header("Label")]
        [SerializeField] private TMP_Text _label;
        [SerializeField] private string _labelText = "Loading";
        [Tooltip("Seconds per dot.")]
        [SerializeField, Min(0.05f)] private float _dotInterval = 0.3f;
        [Tooltip("Seconds to hold after loading, hiding the new scene's heavy first frames.")]
        [SerializeField, Min(0f)] private float _holdAfterLoad = 0.5f;

        [Header("Logo")]
        [SerializeField] private RectTransform _logo;
        [SerializeField, Min(1f)] private float _breathScale = 1.04f;
        [Tooltip("Seconds per half breath.")]
        [SerializeField, Min(0.05f)] private float _breathDuration = 0.55f;

        [Header("Dive into the eye")]
        [Tooltip("Middle of the pupil in the logo, 0..1 from its bottom-left.")]
        [SerializeField] private Vector2 _eyePoint = new(0.396f, 0.425f);
        [Tooltip("Logo scale at which the pupil covers the screen.")]
        [SerializeField, Min(1f)] private float _diveScale = 40f;
        [SerializeField, Min(0.05f)] private float _diveDuration = 0.35f;
        [SerializeField] private Ease _diveEase = Ease.InQuart;

        [Header("Eye opening")]
        [Tooltip("Full-screen cover in the pupil's color, drawn with the UI/IrisHole shader.")]
        [SerializeField] private Image _iris;
        [SerializeField, Min(0.05f)] private float _openDuration = 0.4f;
        [SerializeField] private Ease _openEase = Ease.OutCubic;

        private CanvasGroup _group;
        private Image _background;
        private Material _irisMaterial;
        private Vector2 _logoPosition;
        private Vector2 _logoPivot;
        private Tween _breathTween;
        private Tween _dotsTween;
        private int _dotCount;

        private void Awake()
        {
            _group = GetComponent<CanvasGroup>();
            _background = GetComponent<Image>();
            // Instance copy so animating the hole never dirties the asset.
            _irisMaterial = new Material(_iris.material);
            _iris.material = _irisMaterial;
            _logoPosition = _logo.anchoredPosition;
            _logoPivot = _logo.pivot;
            _group.alpha = 0f;
            _group.blocksRaycasts = false;
            gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            _breathTween?.Kill();
            _dotsTween?.Kill();
            Destroy(_irisMaterial);
        }

        public async Awaitable ShowAsync()
        {
            gameObject.SetActive(true);
            _background.enabled = true;
            _iris.gameObject.SetActive(false);
            _logo.gameObject.SetActive(true);
            _label.gameObject.SetActive(true);
            ResetLogo();
            _label.transform.localScale = Vector3.one;
            _label.alpha = 1f;
            _dotCount = 0;
            ShowNextDot();
            _dotsTween?.Kill();
            _dotsTween = DOVirtual.DelayedCall(_dotInterval, ShowNextDot, ignoreTimeScale: true).SetLoops(-1);
            _group.blocksRaycasts = true;

            TweenPresets.PopIn(_logo).OnComplete(Breathe);
            await TweenPresets.FadeIn(_group).AwaitCompletion();
        }

        public async Awaitable HideAsync()
        {
            await DOVirtual.DelayedCall(_holdAfterLoad, null, ignoreTimeScale: true).AwaitCompletion();

            _breathTween?.Kill();
            _dotsTween?.Kill();
            TweenPresets.PopOut(_label.transform);
            DOVirtual.Float(1f, 0f, _diveDuration * 0.5f, alpha => _label.alpha = alpha).SetUpdate(true);
            await DiveIntoEye().AwaitCompletion();

            _iris.gameObject.SetActive(true);
            _irisMaterial.SetFloat(RadiusId, 0f);
            _background.enabled = false;
            _logo.gameObject.SetActive(false);
            _label.gameObject.SetActive(false);
            await OpenEye().AwaitCompletion();

            _group.blocksRaycasts = false;
            _group.alpha = 0f;
            gameObject.SetActive(false);
        }

        private void Breathe()
        {
            _breathTween = _logo.DOScale(_breathScale, _breathDuration)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }

        private Tween DiveIntoEye()
        {
            _logo.DOKill();
            // Pivot moved onto the eye without moving the image, so the scale zooms into the eye.
            var eyeOffset = Vector2.Scale(_eyePoint - _logo.pivot, _logo.rect.size) * _logo.localScale.x;
            _logo.pivot = _eyePoint;
            _logo.anchoredPosition += eyeOffset;
            return DOTween.Sequence()
                .Join(_logo.DOScale(_diveScale, _diveDuration))
                .Join(_logo.DOAnchorPos(Vector2.zero, _diveDuration))
                .SetEase(_diveEase)
                .SetUpdate(true);
        }

        private Tween OpenEye()
        {
            var fullRadius = 0.5f * new Vector2(Screen.width, Screen.height).magnitude + IrisOverscanPixels;
            return _irisMaterial.DOFloat(fullRadius, RadiusId, _openDuration)
                .SetEase(_openEase)
                .SetUpdate(true);
        }

        private void ResetLogo()
        {
            _logo.DOKill();
            _logo.pivot = _logoPivot;
            _logo.anchoredPosition = _logoPosition;
            _logo.localScale = Vector3.one;
        }

        private void ShowNextDot()
        {
            _dotCount = _dotCount % DotCount + 1;
            // Invisible trailing dots keep the label width fixed.
            var shown = Dots.Substring(0, _dotCount * 2 - 1);
            _label.text = $"{_labelText}{shown}<alpha=#00>{Dots.Substring(shown.Length)}";
        }
    }
}
