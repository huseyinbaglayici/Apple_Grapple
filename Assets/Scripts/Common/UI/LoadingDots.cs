using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Project.Common.UI
{
    [RequireComponent(typeof(TMP_Text))]
    public sealed class LoadingDots : MonoBehaviour
    {
        private const string Dots = ". . .";
        private const int DotCount = 3;
        private const int DotWithSpaceLength = 2;

        [SerializeField] private string _text = "Loading";
        [Tooltip("Seconds per dot.")]
        [SerializeField, Min(0.05f)] private float _interval = 0.3f;

        private TMP_Text _label;
        private Tween _tween;
        private int _dotCount;

        private void Awake() => _label = GetComponent<TMP_Text>();

        private void OnEnable()
        {
            _dotCount = 0;
            ShowNextDot();
            _tween = DOVirtual.DelayedCall(_interval, ShowNextDot, ignoreTimeScale: true).SetLoops(-1);
        }

        private void OnDisable() => _tween?.Kill();

        private void ShowNextDot()
        {
            _dotCount = _dotCount % DotCount + 1;
            var shown = Dots.Substring(0, _dotCount * DotWithSpaceLength - 1);
            _label.text = $"{_text}{shown}<alpha=#00>{Dots.Substring(shown.Length)}";
        }
    }
}
