using DG.Tweening;
using Project.Core.Audio;
using Project.Core.Services;
using Project.Game.Helpers;
using UnityEngine;

namespace Project.Game.Controllers.Unit
{
    public sealed class UnitHitFeedbackController : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer[] _flashRenderers;
        [Tooltip("Draws a sprite as a flat white silhouette.")]
        [SerializeField] private Material _flashMaterial;
        [SerializeField, Min(0f)] private float _flashDuration = 0.13f;

        [Header("Death")]
        [Tooltip("Not Content: Content is flipped for facing.")]
        [SerializeField] private Transform _visual;
        [SerializeField, Min(0f)] private float _deathSlideDistance = 3.3f;
        [SerializeField, Min(0f)] private float _deathSlideDuration = 0.34f;
        [SerializeField, Min(0f)] private float _deathShrinkDuration = 0.5f;
        [SerializeField] private float _deathTilt = 45f;

        private Material[] _defaultMaterials;
        private Tween _flashTween;

        private void Awake()
        {
            _defaultMaterials = new Material[_flashRenderers.Length];
            for (var i = 0; i < _flashRenderers.Length; i++) _defaultMaterials[i] = _flashRenderers[i].sharedMaterial;
        }

        public void PlayHit()
        {
            AppServices.Get<AudioService>().PlaySfx(AudioIds.UnitHit);
            _flashTween?.Kill();
            SetFlash(true);
            _flashTween = DOVirtual.DelayedCall(_flashDuration, () => SetFlash(false), ignoreTimeScale: false)
                .SetLink(gameObject);
        }

        public void PlayDeath(Vector2 direction)
        {
            var tilt = Random.value < 0.5f ? -_deathTilt : _deathTilt;
            var target = transform.position + (Vector3)(direction.normalized * _deathSlideDistance);
            DOTween.Sequence()
                .Insert(0f, transform.DOMove(target, _deathSlideDuration).SetEase(Ease.OutCubic))
                .Insert(0f, _visual.DOScale(Vector3.zero, _deathShrinkDuration).SetEase(Ease.OutQuad))
                .Insert(0f, _visual.DOLocalRotate(new Vector3(0f, 0f, tilt), _deathShrinkDuration, RotateMode.LocalAxisAdd))
                .SetLink(gameObject)
                .OnComplete(() => gameObject.SetActive(false));
        }

        private void SetFlash(bool on)
        {
            for (var i = 0; i < _flashRenderers.Length; i++)
                _flashRenderers[i].sharedMaterial = on ? _flashMaterial : _defaultMaterials[i];
        }
    }
}
